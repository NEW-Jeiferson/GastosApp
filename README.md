README

Gastos app 

Es una app de .net maui para registrar gastos personales
Permite ver la lista de gastos, agregar uno y ver el detalle de cada gasto.
Los datos se guardan en el dispositivo y no se pierden al cerrar la app

Como ejecutarla

Abrir gastosApp.sln en visual estudio 2022 o superior a .net 10
Tienes que elegir Windows machine como el destino 
Presiona F5 para ejecutarla o puedes darle a run dentro de visual estudio.


Arquitectura que utilizaremos.

MVVM 
Views : (Xaml) : aquí solo se muestran datos y llaman comandos.
ViewModels : Logica, validación y estados
Repository: único lugar que lee y escribe en el sql
Models : la clase de gastos ( id, descripción, monto, fecha …….)




Los datos de prueba 

Almuerzo = 350 hoy
Transporte = 150 ayer 
Supermercado =  2450 hace 3 Dias


Rol de cada persona en el proyecto

persona1 : Modelos (c#)
persona2 : Base de datos (sqlite)
persona3 : Crear repositorio (c#)
persona4 : Interfas de la lista (Xaml)
persona5 : Logica de lista (ViewModel)
persona6 : interface de registro (Xaml)
persona7 : Validaciones (c#)
persona8 : Detalle y navegacion.
persona9 : Pruebas de funcionamiento y defensa.