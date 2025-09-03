create database Colegio;

use Colegio;

create table estudiantes (
id int primary key identity (1,1),
nombre varchar (30),
apellido varchar (30),
correo varchar (60)
);

create table profesores (
id int primary key identity (1,1),
nombre varchar (30),
apellido varchar (30),
correo varchar (60)
);

create table materias (
id int primary key identity (1,1),
nombre varchar (60),
profesor_id int,
foreign key (profesor_id) references profesores(id)
);

create table notas (
id int primary key identity (1,1),
estudiante_id int,
materias_id int,
nota tinyint check (nota between 1 and 3
),
valor decimal (4,2) check (valor >= 0 and valor <=5),
fecha_registro date default getdate(),
foreign key (estudiante_id) references estudiantes(id),
foreign key (materias_id) references materias(id),
unique (estudiante_id, materias_id, nota)
);

insert into  estudiantes (nombre, apellido, correo)
values 
('Carlos', 'Gonzalez', 'ccgz@hotmail.com'),
('Adriana', 'Novoa', 'anovpin@hotmail.com'
);

insert into profesores (nombre, apellido, correo)
values
('Alex','Cifuentes', 'alexCifu@hc.com'),
('Nataly', 'Acevedo', 'Nata@hc.com'),
('Wilson', 'Tavares', 'Wt@hc.com'
);

insert into materias (nombre, profesor_id)
values
('Español', 1),
('Matematicas', 2),
('Ingles', 3);

insert into notas (estudiante_id, materias_id,nota, valor)
values
(1,1,1,3.5),
(1,1,2,3.0),
(1,1,3,4.0);

insert into notas (estudiante_id, materias_id, nota, valor)
values
(1,2,1,3.7),
(1,2,2,4.0),
(1,2,3,3.0);

insert into notas (estudiante_id, materias_id, nota, valor)
values
(2,3,1,4.0),
(2,3,2,3.5),
(2,3,3,4.5);

select 
e.nombre as estudiante,
a.nombre as materias,
ROUND (avg(n.valor),2) as nota_final
from notas n
join estudiantes e on n.estudiante_id = e.id
join materias a on n.materias_id = a.id
group by e.nombre, a.nombre;