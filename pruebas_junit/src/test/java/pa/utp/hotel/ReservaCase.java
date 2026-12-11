package pa.utp.hotel;

import java.net.http.HttpResponse;
import java.time.LocalDate;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import org.jsoup.nodes.Document;
import org.jsoup.nodes.Element;
import static org.junit.jupiter.api.Assertions.*;

/** Precondiciones y oráculos públicos compartidos, no lógica interna del sistema. */
final class ReservaCase {
    final HotelHttp web;
    final String roomName;
    final LocalDate arrival;
    final Map<String,String> form = new LinkedHashMap<>();

    ReservaCase(int number) throws Exception { this(number, "admin_junit"); }

    ReservaCase(int number, String user) throws Exception {
        String id = String.format("TC%03d", number);
        roomName = String.format("J%03d", number);
        arrival = LocalDate.parse(System.getProperty("hotel.date"));
        // Preparación solo mediante páginas públicas de administración/consulta.
        HotelHttp admin = new HotelHttp(id);
        admin.login("admin_junit");
        Document catalog = HotelHttp.html(admin.get(number == 22 ? "/habitaciones?inactivos=1" : "/habitaciones"));
        Element row = catalog.select("tbody tr").stream()
                .filter(r -> r.selectFirst("td") != null && r.selectFirst("td").text().equals(roomName)).findFirst().orElseThrow();
        String edit = row.selectFirst("a[href*='editar=']").attr("href");
        String roomId = edit.substring(edit.indexOf("editar=") + 7).split("&")[0];
        Document booking = HotelHttp.html(admin.get("/reservas?buscar=1&fecha_entrada=" + arrival + "&fecha_salida=" + arrival.plusDays(2) + "&cantidad_huespedes=2"));
        Element client = booking.selectFirst("select[name=id_cliente] option[value]:not([value=''])");
        assertNotNull(client, "Precondición: cliente disponible");
        web = user.equals("admin_junit") ? admin : new HotelHttp(id);
        if (web != admin) web.login(user);
        form.put("id_cliente", client.val()); form.put("id_habitacion", roomId);
        form.put("fecha_entrada", arrival.toString()); form.put("fecha_salida", arrival.plusDays(2).toString());
        form.put("cantidad_huespedes", "2"); form.put("id_estado_reserva", "2");
        form.put("descuento", "0.00"); form.put("observaciones", id);
        form.put("csrf_token", web.csrf);
    }

    ReservaCase with(String key, String value) { form.put(key, value); return this; }

    private List<Element> listed(Document document) {
        return document.select("table tbody tr").stream()
                .filter(r -> r.select("td").size() >= 9 && r.select("td").get(2).text().equals(roomName)).toList();
    }

    void accepted(String state, String total, String suffix) throws Exception {
        int before = listed(HotelHttp.html(web.get("/reservas"))).size();
        HttpResponse<String> response = web.post("/reservas", form);
        web.evidence(suffix + "-respuesta", response);
        assertEquals(302, response.statusCode(), "Debe registrar y redirigir; " + HotelHttp.html(response).select(".alert").text());
        var listResponse = web.get("/reservas"); web.evidence(suffix + "-listado", listResponse);
        List<Element> rows = listed(HotelHttp.html(listResponse));
        assertEquals(before + 1, rows.size(), "Debe existir exactamente una nueva reserva visible");
        Element row = rows.get(0);
        assertEquals(state, row.select("td").get(4).text(), "Estado visible");
        assertEquals(total, row.select("td").get(6).text(), "Total visible incluyendo impuesto y descuento");
        assertTrue(row.select("td").get(3).text().contains(form.get("fecha_entrada")), "Fecha de entrada visible");
    }

    void accepted(String state, String total) throws Exception { accepted(state,total,"final"); }

    void rejected(int status, String message) throws Exception {
        int before = listed(HotelHttp.html(web.get("/reservas"))).size();
        var response = web.post("/reservas", form);
        web.evidence("final-respuesta", response);
        var listResponse = web.get("/reservas"); web.evidence("final-listado", listResponse);
        assertAll("Rechazo sin persistencia observable",
            () -> assertEquals(status, response.statusCode(), "Código HTTP de rechazo"),
            () -> assertTrue(HotelHttp.html(response).text().contains(message), "Mensaje esperado: " + message),
            () -> assertEquals(before, listed(HotelHttp.html(listResponse)).size(), "No debe agregarse una reserva"));
    }
}
