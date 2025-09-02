create database if not exists parqueadero;
use parqueadero;

create table if not exists carros(
placa varchar(7) primary key,
marca varchar(15),
color varchar(10));

create table if not exists personas(
id int primary key auto_increment,
nombre varchar(50),
telefono varchar(11),
documento varchar(20)
);