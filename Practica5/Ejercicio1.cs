/*1. Se requiere modelar un puente de un solo sentido, el puente solo soporta el peso de 5
unidades de peso. Cada auto pesa 1 unidad, cada camioneta pesa 2 unidades y cada camión
3 unidades. Suponga que hay una cantidad innumerable de vehículos (A autos, B
camionetas y C camiones).
a. Realice la solución suponiendo que todos los vehículos tienen la misma prioridad.*/
//Ejercicio durisimo para arrancar lo tuve que mirar
Procedure Puente is
    Task Puente is
        Entry auto();
        Entry camioneta();
        Entry camion();
        Entry salida(peso:IN integer);
    End Puente;
    Task Type Auto;
    Task Type Camioneta;
    Task Type Camion;
    arrAuto:array(1..A) of Auto;
    arrCamioneta:array(1..B) of Camioneta;
    arrCamion:array(1..C) of Camion;

    Task Body Auto is
        peso: integer:=1;
    Begin
        Puente.auto();
        //pasar por el puente
        Puente.salida(peso);
    End Auto;

    Task Body Camioneta is
        peso: integer:=2;
    Begin
        Puente.camioneta();
        //pasar por el puente
        Puente.salida(peso);
    End Camioneta;

    Task Body Camion is
        peso: integer:=3;
    Begin
        Puente.camion();
        //pasar por el puente
        Puente.salida(peso);
    End Camion;

    Task Body Puente is
        pesoAct:integer :=1;
    Begin
        loop
            select
                accept salida(peso:IN integer) do
                    pesoAct:= pesoActual-peso;
                end salida;
                or when(pesoAct+1<=5)=> accept auto();
                or when(pesoAct+2<=5)=> accept camioneta();
                or when(pesoAct+3<=5)=> accept camion();
            end select;
        end loop;
    end Puente;

    Begin
        null;
    End Puente;

