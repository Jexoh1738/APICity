-- Run this once in Supabase: Dashboard > SQL Editor > New query > paste > Run

create table if not exists categories (
    slug         text primary key,
    name         text not null,
    description  text,
    sort_order   int  not null default 0
);

create table if not exists apis (
    id            bigint generated always as identity primary key,
    name          text not null,
    category_slug text not null references categories(slug),
    description   text,
    url           text not null,
    license       text,          -- proves it's open source (MIT, Apache-2.0, ...)
    version       text,          -- latest version we verified
    last_checked  date,          -- when we last confirmed it works
    created_at    timestamptz not null default now()
);

-- Anyone can READ the catalogue. Nobody can change it from the website.
alter table categories enable row level security;
alter table apis       enable row level security;

create policy "public can read categories" on categories for select using (true);
create policy "public can read apis"       on apis       for select using (true);

-- The 6 categories (change the last two if you pick different ones)
insert into categories (slug, name, description, sort_order) values
  ('maps',    'Maps',            'Geocoding, routing and map tiles.',       1),
  ('weather', 'Weather',         'Forecasts, history and climate data.',    2),
  ('finance', 'Finance',         'Exchange rates, markets and economics.',  3),
  ('data',    'Data Analysis',   'Datasets, statistics and processing.',    4),
  ('science', 'Science & Space', 'Astronomy, research and open science.',   5),
  ('news',    'Language & News', 'Translation, text tools and open news.',  6)
on conflict (slug) do nothing;

-- Example of adding one API (replace with real, verified ones):
-- insert into apis (name, category_slug, description, url, license, version, last_checked)
-- values ('Example API', 'maps', 'What it does.', 'https://example.com/docs', 'MIT', 'v1.0', '2026-11-30');
