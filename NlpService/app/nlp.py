import httpx
from .config import OLLAMA_URL, OLLAMA_MODEL, OLLAMA_TIMEOUT_SECONDS
from .prompt import build_messages
from .sql_validator import classify_sql, validate_against_schema

def call_ollama(messages: list) -> str:
    url = f"{OLLAMA_URL}/api/chat"
    payload = {
        "model": OLLAMA_MODEL,
        "messages": messages,
        "stream": False,
        "options": {
            "temperature": 0.1
        }
    }
    with httpx.Client(timeout=OLLAMA_TIMEOUT_SECONDS) as client:
        resp = client.post(url, json=payload)
        resp.raise_for_status()
        data = resp.json()
        return data.get("message", {}).get("content", "").strip()

def clean_sql(raw: str) -> str:
    # Retire d'éventuelles balises Markdown ```sql ... ```
    s = raw.strip()
    if s.startswith("```"):
        s = s.split("```", 2)[-1]
        if s.startswith("sql"):
            s = s[3:]
        s = s.strip("` \n")
    return s.strip()

def interpret(question: str, schema: list) -> dict:
    if not question or not schema:
        return {
            "proposalText": "Je n'ai pas pu interpréter la demande (question ou schéma manquant).",
            "sql": None,
            "intent": "unknown"
        }

    messages = build_messages(question, schema)

    try:
        raw = call_ollama(messages)
    except Exception as e:
        return {
            "proposalText": f"Erreur lors de l'appel au modèle NLP : {e}",
            "sql": None,
            "intent": "unknown"
        }

    sql = clean_sql(raw)

    if sql.upper().startswith("IMPOSSIBLE") or not sql:
        return {
            "proposalText": "Je n'ai pas pu générer de requête pour cette demande.",
            "sql": None,
            "intent": "unknown"
        }

    intent = classify_sql(sql)

    if intent == "read":
        ok, err = validate_against_schema(sql, schema)
        if not ok:
            return {
                "proposalText": f"La requête générée référence des éléments inconnus : {err}",
                "sql": sql,
                "intent": "unknown"
            }

    if intent == "write":
        return {
            "proposalText": "Cette demande nécessite une modification de la base de données. Un administrateur doit l'autoriser.",
            "sql": sql,
            "intent": "write"
        }

    # Proposition lisible (à améliorer plus tard avec des formulations métier)
    proposal = "J'ai compris votre demande. Je vais interroger la base de données pour récupérer les résultats correspondants. Confirmez-vous ?"
    return {
        "proposalText": proposal,
        "sql": sql,
        "intent": intent
    }