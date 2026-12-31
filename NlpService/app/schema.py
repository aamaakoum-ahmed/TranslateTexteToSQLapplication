import psycopg
from .config import PG_CONFIG

def list_tables():
    with psycopg.connect(**PG_CONFIG) as conn:
        with conn.cursor() as cur:
            cur.execute("""
                SELECT t.table_name, COALESCE(s.n_live_tup, 0) AS approx_rows
                FROM information_schema.tables t
                LEFT JOIN pg_stat_user_tables s ON s.relname = t.table_name
                WHERE t.table_schema = 'public' AND t.table_type = 'BASE TABLE'
                ORDER BY t.table_name;
            """)
            tables = [{"name": r[0], "approxRows": int(r[1]), "columns": []} for r in cur.fetchall()]

            cur.execute("""
                SELECT table_name, column_name, data_type, is_nullable
                FROM information_schema.columns
                WHERE table_schema = 'public'
                ORDER BY table_name, ordinal_position;
            """)
            cols = {}
            for tname, cname, dtype, nullable in cur.fetchall():
                cols.setdefault(tname, []).append({
                    "name": cname,
                    "type": dtype,
                    "nullable": (nullable == "YES"),
                })

            for t in tables:
                t["columns"] = cols.get(t["name"], [])
            return tables