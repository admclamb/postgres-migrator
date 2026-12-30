create table statuses (
    id smallint primary key,
    name varchar(60) not null
);

create table items (
    id uuid primary key,
    status smallint not null references statuses (id)
);
