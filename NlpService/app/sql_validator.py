import pglast
from pglast import parse_sql
from pglast.ast import SelectStmt, InsertStmt, UpdateStmt, DeleteStmt

WRITE_TYPES = (InsertStmt, UpdateStmt, DeleteStmt)

def classify_sql(sql: str) -> str :
    """
        Retourne 'read', 'write', 'unknown'.
    """
    if not sql or not sql.strip():
        return "unknown"
    try :
        stmts = parse_sql(sql)
    except Exception:
        return "unknown"
    if not stmts:
        return "unknown"
    for stmt in stmts :
        node = stmt.stmt
        if isinstance(node, WRITE_TYPES):
            return "write"
        if not isinstance(node, SelectStmt):
            return "write"
    return "read"

def extract_tables(sql: str) -> list:
    tables = []
    try:
        stmts = parse_sql(sql)
    except Exception:
        return tables

    def visit(node):
        if hasattr(node, "relname") and getattr(node, "relname", None):
            tables.append(node.relname)
        for child in getattr(node, "__dict__", {}).values():
            if isinstance(child, list):
                for c in child:
                    visit(c)
            elif hasattr(child, "__dict__"):
                visit(child)
    for stmt in stmts :
        visit(stmt.stmt)
    return list(set(tables))

def validate_against_schema(sql: str, schema: list) -> tuple[bool, str]:
    known_tables = {t.get("name") for t in schema}
    used_tables = extract_tables(sql)
    unknown = [t for t in used_tables if t not in known_tables]
    if unknown :
        return False, f"Tables inconnues dans le schema : {', '.join(unknown)}"
    return True, ""