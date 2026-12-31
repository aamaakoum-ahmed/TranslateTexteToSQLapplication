import json

SYSTEM_PROMPT = """Tu es un assistant expert en SQL PostgreSQL.
Tu reçois une question en langage naturel et un schéma de base de données.
Tu dois générer UNIQUEMENT une requête SQL PostgreSQL valide qui répond à la question.

Règles STRICTES :
- Génère uniquement une instruction SELECT (lecture seule).
- N'utilise QUE les tables et colonnes présentes dans le schéma fourni.
- N'invente aucune table ni colonne.
- Ne mets pas de commentaires, pas d'explications, pas de texte avant ou après.
- Réponds uniquement par le SQL, sans balises Markdown.
- Si la question ne peut pas être répondue avec le schéma, réponds exactement : IMPOSSIBLE
"""

def build_user_prompt(question: str, schema: list) -> str :
    compact = []
    for elem in schema:
        compact.append({
            "table" : elem.get("name"),
            "columns" : [c.get("name") for c in elem.get("columns", [])]
        })
    schema_json = json.dumps(compact, ensure_ascii=False)
    return f"""Schema de la base Postgres : 
    {schema_json}
    Question de l'utilisateur : 
    {question}
    Genere la requete SQL SELECT correspondante """

def build_messages(question: str, schema: list) -> list :
    return [
        {"role": "system", "content": SYSTEM_PROMPT},
        {"role": "user", "content": build_user_prompt(question, schema)}
    ]