from fastapi import FastAPI, Header, HTTPException
from . import schema, nlp
from .config import INTERNAL_API_KEY

app = FastAPI(title="Translate to SQL - NLP Service")

def check_key(key: str | None):
    if not INTERNAL_API_KEY or key != INTERNAL_API_KEY:
        raise HTTPException(status_code=401, detail="Unauthorized")

@app.get("/health")
def health():
    return {"status": "ok"}

@app.get("/schema/tables")
def get_tables(x_internal_api_key: str | None = Header(default=None)):
    check_key(x_internal_api_key)
    return {"tables": schema.list_tables()}

@app.post("/nlp/interpret")
def interpret(payload: dict, x_internal_api_key: str | None = Header(default=None)):
    check_key(x_internal_api_key)
    return nlp.interpret(payload.get("question", ""), payload.get("schema", []))