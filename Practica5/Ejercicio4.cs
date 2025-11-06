/*En una clínica existe un médico de guardia que recibe continuamente peticiones de
atención de las E enfermeras que trabajan en su piso y de las P personas que llegan a la
clínica ser atendidos.
Cuando una persona necesita que la atiendan espera a lo sumo 5 minutos a que el médico lo
haga, si pasado ese tiempo no lo hace, espera 10 minutos y vuelve a requerir la atención del
médico. Si no es atendida tres veces, se enoja y se retira de la clínica.
Cuando una enfermera requiere la atención del médico, si este no lo atiende inmediatamente
le hace una nota y se la deja en el consultorio para que esta resuelva su pedido en el
momento que pueda (el pedido puede ser que el médico le firme algún papel). Cuando la
petición ha sido recibida por el médico o la nota ha sido dejada en el escritorio, continúa
trabajando y haciendo más peticiones.
El médico atiende los pedidos teniendo dándoles prioridad a los enfermos que llegan para ser
atendidos. Cuando atiende un pedido, recibe la solicitud y la procesa durante un cierto
tiempo. Cuando está libre aprovecha a procesar las notas dejadas por las enfermeras. */
//Puede tener errores, pero por ahora lo dejo asi, me re quemo este ejercicio
//bueno esta mal si o si lo del escritorio, lo quise hacer como el ejemplo 4 del profesor, 
//pero claro los clientes ahi no hacian nada hasta que sean atendidos, aca las enfermeras 
//tienen que seguir haciendo, por lo tanto esta mal, debo usar si o si una cola

Procedure Clinica is
    Task Type Persona;
    Task Type Enfermera
        Entry Ident(Pos:In integer);
        Entry Respuesta(NotaFirm:in texto);
    END Enfermera;


    arrP:array(1..P) of Persona;
    arrE:array(1..E) of Enfermera;

    Task Medico is
        Entry atencionP
        Entry atencionE(nota:IN/OUT texto);
    END Medico;

    Task Escritorio is
        dejarNota(IdE:IN integer;nota:IN texto);
        recogerNota(idE:OUT integer;nota:OUT texto);
    END Escritorio;

    Task Body Persona is
        enojo:integer:=0;
    Begin
        while(enojo<3) do
            SELECT
                Medico.atencionP;
                enojo:=0;
            OR DELAY 300
                enojo:=enojo + 1;
            END SELECT
            if (enojo<3) then delay 600;
        end while
    END PERSONA;

    Task Body Enfermera is
        id:int;
    Begin
        Accept Ident(Pos:In integer) do
            id:Pos;
        end Ident;
        loop
            
            SELECT accept 
                Medico.respuesta(nota:IN texto);
                //hacer algo con la nota firmada
            OR
                //trabajar
                nota:=generarConsulta();
                SELECT
                    Medico.atencionE(nota);
                    //hacer algo con la nota firmada
                ELSE
                    Escritorio.dejarNota(id,nota);
                END SELECT;
            END SELECT;
        end loop;
    END Enfermera;

    Task Body Medico is
    Begin
        loop
            SELECT
                accept atencionP;
            OR
                when (atencionP’count=0) => 
                    accept atencionE(nota:IN/OUT texto) is
                        procesarNota(nota);
                    END atencionE;
            OR
                if (atencionP’count=0&&atencionE’count=0) do //no puedo usar when segun las consideraciones porque no uso un accept aca, pero tambien dice que lo de la cantidad lo puedo preguntar en los when o debtro de alguna condicion booleana
                    Escritorio.Siguiente(idE,Nota)
                    procesarNota(Nota);
                    arrE(idE).respuesta(nota);
                end if;
            END SELECT;
        END loop;
    END Medico;

    Task Body Escritorio is
    Begin
        loop
            accept recogerNota(idE:OUT integer;nota:OUT texto) do
                accept dejarNota(IdE:IN integer;Nota:IN texto) do
                    idE:=IdE;
                    nota:=Nota;
                END dejarNota;
            End recogerNota;
        end loop;
    End Escritorio;

Begin
    For i in(1..E) loop
        arrE(i).Ident(i);
    end loop;
END Clinica;