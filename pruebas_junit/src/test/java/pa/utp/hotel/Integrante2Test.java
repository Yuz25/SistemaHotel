package pa.utp.hotel;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

/** Bloque de 12 escenarios para revisión y sustentación del integrante 2. */
@Tag("integrante2")
class Integrante2Test {

    @Test
    @DisplayName("TC013 | AVL | Descuento negativo")
    void TC013() throws Exception {
        new ReservaCase(13).with("descuento","-0.01").rejected(400,"Descuento");
    }

    @Test
    @DisplayName("TC014 | AVL | Descuento mayor que hospedaje")
    void TC014() throws Exception {
        new ReservaCase(14).with("descuento","200.01").rejected(400,"descuento supera");
    }

    @Test
    @DisplayName("TC015 | CE | Descuento con tres decimales")
    void TC015() throws Exception {
        new ReservaCase(15).with("descuento","0.001").rejected(400,"dos decimales");
    }

    @Test
    @DisplayName("TC016 | AVL | Observaciones de 500 caracteres")
    void TC016() throws Exception {
        new ReservaCase(16).with("observaciones","A".repeat(500)).accepted("Confirmada","B/. 214.00");
    }

    @Test
    @DisplayName("TC017 | AVL | Observaciones de 501 caracteres")
    void TC017() throws Exception {
        new ReservaCase(17).with("observaciones","A".repeat(501)).rejected(400,"máximo 500");
    }

    @Test
    @DisplayName("TC018 | TD | Estado inicial no permitido")
    void TC018() throws Exception {
        new ReservaCase(18).with("id_estado_reserva","4").rejected(400,"Pendiente o Confirmada");
    }

    @Test
    @DisplayName("TC019 | TD | Habitación con fechas solapadas")
    void TC019() throws Exception {
        ReservaCase c=new ReservaCase(19); c.accepted("Confirmada","B/. 214.00","precondicion"); c.rejected(400,"ya tiene una reserva");
    }

    @Test
    @DisplayName("TC020 | COMB | Reservas de fechas contiguas")
    void TC020() throws Exception {
        ReservaCase c=new ReservaCase(20); c.accepted("Confirmada","B/. 214.00","precondicion"); c.with("fecha_entrada",c.arrival.plusDays(2).toString()).with("fecha_salida",c.arrival.plusDays(4).toString()).accepted("Confirmada","B/. 214.00");
    }

    @Test
    @DisplayName("TC021 | TD | Habitación en mantenimiento")
    void TC021() throws Exception {
        new ReservaCase(21).rejected(400,"mantenimiento");
    }

    @Test
    @DisplayName("TC022 | TD | Habitación inactiva")
    void TC022() throws Exception {
        new ReservaCase(22).rejected(400,"no está activa");
    }

    @Test
    @DisplayName("TC023 | SEG | Supervisor intenta registrar")
    void TC023() throws Exception {
        new ReservaCase(23,"supervisor_junit").rejected(403,"no tiene permiso");
    }

    @Test
    @DisplayName("TC024 | CE | Fecha sin formato del formulario")
    void TC024() throws Exception {
        ReservaCase c=new ReservaCase(24); c.with("fecha_entrada",c.arrival.toString().replace("-","")).rejected(400,"fecha inválida");
    }
}
