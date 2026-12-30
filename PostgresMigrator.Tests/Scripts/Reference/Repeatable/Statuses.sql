insert into statuses (id, name)
values
    (1, 'Draft'),
    (2, 'Published')
on conflict (id) do update
set name = excluded.name;
