-- APICity: confirm the database is read-only for the public.
-- Run in Supabase > SQL Editor. Read the results, nothing here changes data.

-- 1) RLS must be ON for both tables (rowsecurity = true)
select tablename, rowsecurity
from pg_tables
where schemaname = 'public' and tablename in ('categories', 'apis');

-- 2) Only SELECT policies should exist (cmd = SELECT). Anything else = problem.
select tablename, policyname, cmd, roles
from pg_policies
where schemaname = 'public' and tablename in ('categories', 'apis');

-- 3) The anon role should hold no write rights. Expect NO rows with INSERT/UPDATE/DELETE.
select table_name, privilege_type
from information_schema.role_table_grants
where grantee = 'anon' and table_schema = 'public'
  and table_name in ('categories', 'apis')
  and privilege_type in ('INSERT', 'UPDATE', 'DELETE');
