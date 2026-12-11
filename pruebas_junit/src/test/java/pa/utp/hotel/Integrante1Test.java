package pa.utp.hotel;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/** Bloque de 12 escenarios para revisión y sustentación del integrante 1. */
@Tag("integrante1")
class Integrante1Test {

    @Test
    @DisplayName("TC001 | CE | Registro pendiente válido")
    void TC001() throws Exception {
        new ReservaCase(1).with("id_estado_reserva","1").accepted("Pendiente","B/. 214.00");
    }

    @Test
    @DisplayName("TC002 | CE | Registro confirmado válido")
    void TC002() throws Exception {
        new ReservaCase(2).accepted("Confirmada","B/. 214.00");
    }

    @Test
    @DisplayName("TC003 | AVL | Estancia mínima de una noche")
    void TC003() throws Exception {
        ReservaCase c=new ReservaCase(3); c.with("fecha_salida",c.arrival.plusDays(1).toString()).accepted("Confirmada","B/. 107.00");
    }

    @Test
    @DisplayName("TC004 | AVL | Entrada igual a salida")
    void TC004() throws Exception {
        ReservaCase c=new ReservaCase(4); c.with("fecha_salida",c.arrival.toString()).rejected(400,"posterior");
    }

    @Test
    @DisplayName("TC005 | CE | Salida anterior a entrada")
    void TC005() throws Exception {
        ReservaCase c=new ReservaCase(5); c.with("fecha_salida",c.arrival.minusDays(1).toString()).rejected(400,"posterior");
    }

    @Test
    @DisplayName("TC006 | CE | Cliente obligatorio")
    void TC006() throws Exception {
        new ReservaCase(6).with("id_cliente","").rejected(400,"Cliente");
    }

    @Test
    @DisplayName("TC007 | AVL | Huéspedes bajo el mínimo")
    void TC007() throws Exception {
        new ReservaCase(7).with("cantidad_huespedes","0").rejected(400,"Huéspedes");
    }

    @Test
    @DisplayName("TC008 | AVL | Huéspedes en el mínimo")
    void TC008() throws Exception {
        new ReservaCase(8).with("cantidad_huespedes","1").accepted("Confirmada","B/. 214.00");
    }

    @Test
    @DisplayName("TC009 | AVL | Huéspedes en capacidad máxima")
    void TC009() throws Exception {
        new ReservaCase(9).with("cantidad_huespedes","2").accepted("Confirmada","B/. 214.00");
    }

    @Test
    @DisplayName("TC010 | AVL | Huéspedes sobre capacidad")
    void TC010() throws Exception {
        new ReservaCase(10).with("cantidad_huespedes","3").rejected(400,"capacidad");
    }

    @Test
    @DisplayName("TC011 | AVL | Descuento en mínimo cero")
    void TC011() throws Exception {
        new ReservaCase(11).with("descuento","0.00").accepted("Confirmada","B/. 214.00");
    }

    @Test
    @DisplayName("TC012 | AVL | Descuento igual al hospedaje")
    void TC012() throws Exception {
        new ReservaCase(12).with("descuento","200.00").accepted("Confirmada","B/. 14.00");
    }
}
