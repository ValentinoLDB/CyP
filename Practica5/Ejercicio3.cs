/*Se dispone de un sistema compuesto por 1 central y 2 procesos. Los procesos envían
señales a la central. La central comienza su ejecución tomando una señal del proceso 1,
luego toma aleatoriamente señales de cualquiera de los dos indefinidamente. Al recibir una
señal de proceso 2, recibe señales del mismo proceso durante 3 minutos.
El proceso 1 envía una señal que es considerada vieja (se deshecha) si en 2 minutos no fue
recibida.
El proceso 2 envía una señal, si no es recibida en ese instante espera 1 minuto y vuelve a
mandarla (no se deshecha).*/

Procedure Sistema is

Task Procesador1
Task Procesador2

Task Central is
    Entry senal1(S:IN texto);
    Entry senal2(S:IN texto);
    Entry reset;
End Central;

Task Timer is
    Entry iniciar;
End Timer;

Task Body Procesador1 is
    senal:texto;
Begin
    senal:= generarSenal();
    loop
        SELECT
            Central.senal1(senal);
        OR DELAY 120
            null;
        end SELECT;
    end loop;
End Procesador1;

Task Body Procesador2 is
    senal:texto
    Ok:boolean:=false
Begin
    loop
        if(Ok=false) senal=generarSenal();
        SELECT
            Central.senal2(senal);
            Ok:=false;
        OR DELAY 60
            Ok:=true;
        end SELECT;
    end loop;
End Procesador2;

Task Body Central is
    restrict:boolean:=false
Begin
    accept senal1(S:IN texto) do
        Resultado:=procesar(S);
    end senal1;
    //hacer algo con Resultado
    loop
        SELECT
            when(restrict=false) => accept senal1(S:IN texto) do
                Resultado:= procesar(S);
            end senal1;
            //hacer algo con resultado
        OR
            accept senal2(S:IN texto) do
                Resultado:= procesar(S);
            end senal2;
            if(restict=false) do
                restrict:=true;
                Timer.iniciar;
            end if;
            //hacer algo con resultado
        OR 
            when(restrict=true)=> reset is
                restict:=false;
            end reset;
        end SELECT
    end loop
End Central;

Task Body Timer is
Begin
    loop
        accept Central.iniciar;
        delay 180;
        Central.reset;
    end loop;
End Timer;

Begin
    null;
End Sistema;

