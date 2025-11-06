/*Se quiere modelar la cola de un banco que atiende un solo empleado, los clientes llegan y si
esperan más de 10 minutos se retiran.*/

Procedure Banco is
    Task Empleado is
        Entry Pedido(D:IN texto;R:OUT texto);
    End Empleado;

    Task Type Cliente;

    arrClientes: array(1..N) of Cliente;

    Task Body Cliente is
        Resultado:texto;
    Begin
        SELECT
            Empleado.pedido("datos",Resultado);
        OR DELAY 600.0//10 MINS
            NULL
        END SELECT
        retirarse();
    End cliente;

    Task Body Empelado is
    Begin
        loop
            accept Pedido(D:IN texto;R:OUT texto) do
                R=resolverPedido(D);
            end Pedido;
        end loop;
    End empleado;

    Begin
        null;
    End Banco;

