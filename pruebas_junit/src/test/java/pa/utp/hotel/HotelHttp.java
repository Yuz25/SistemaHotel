package pa.utp.hotel;

import java.io.IOException;
import java.net.CookieManager;
import java.net.CookiePolicy;
import java.net.URI;
import java.net.URLEncoder;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.Duration;
import java.util.Map;
import java.util.stream.Collectors;
import org.jsoup.Jsoup;
import org.jsoup.nodes.Document;
import org.jsoup.nodes.Element;
import static org.junit.jupiter.api.Assertions.*;

/** Cliente externo: solo HTTP/HTML. No importa Python ni consulta la base de datos. */
final class HotelHttp {
    private final URI base;
    private final HttpClient client;
    private final String id;
    String csrf;

    HotelHttp(String id) {
        this.id = id;
        String url = System.getProperty("hotel.url", "");
        assertFalse(url.isBlank(), "Ejecute tools/run_junit.py para crear un entorno aislado.");
        base = URI.create(url);
        assertTrue(base.getHost().equals("127.0.0.1") || base.getHost().equals("localhost"),
                "Las pruebas solo admiten un destino local explícito.");
        client = HttpClient.newBuilder().connectTimeout(Duration.ofSeconds(10))
                .cookieHandler(new CookieManager(null, CookiePolicy.ACCEPT_ALL))
                .followRedirects(HttpClient.Redirect.NEVER).build();
    }

    HttpResponse<String> get(String path) throws Exception {
        return client.send(HttpRequest.newBuilder(base.resolve(path)).timeout(Duration.ofSeconds(20)).GET().build(),
                HttpResponse.BodyHandlers.ofString(StandardCharsets.UTF_8));
    }

    HttpResponse<String> post(String path, Map<String, String> values) throws Exception {
        String body = values.entrySet().stream().map(e -> encode(e.getKey()) + "=" + encode(e.getValue()))
                .collect(Collectors.joining("&"));
        return client.send(HttpRequest.newBuilder(base.resolve(path)).timeout(Duration.ofSeconds(20))
                .header("Content-Type", "application/x-www-form-urlencoded; charset=UTF-8")
                .POST(HttpRequest.BodyPublishers.ofString(body, StandardCharsets.UTF_8)).build(),
                HttpResponse.BodyHandlers.ofString(StandardCharsets.UTF_8));
    }

    void login(String user) throws Exception {
        Document page = html(get("/login"));
        String initial = page.selectFirst("input[name=csrf_token]").val();
        var response = post("/login", Map.of("usuario", user, "password", System.getenv("HOTEL_JUNIT_PASSWORD"), "csrf_token", initial));
        assertEquals(302, response.statusCode(), "Precondición: iniciar sesión");
        page = html(get("/"));
        Element token = page.selectFirst("input[name=csrf_token]");
        assertNotNull(token, "Precondición: sesión válida");
        csrf = token.val();
    }

    static Document html(HttpResponse<String> response) { return Jsoup.parse(response.body()); }
    static String encode(String value) { return URLEncoder.encode(value, StandardCharsets.UTF_8); }

    void evidence(String suffix, HttpResponse<String> response) throws IOException {
        Document document = html(response);
        document.select("input[name=csrf_token]").val("REDACTADO");
        document.select("input[type=password]").val("");
        Path folder = Path.of(System.getProperty("hotel.evidence", "target/evidencias"));
        Files.createDirectories(folder);
        Files.writeString(folder.resolve(id + "-" + suffix + ".html"), document.outerHtml(), StandardCharsets.UTF_8);
        Files.writeString(folder.resolve(id + "-" + suffix + ".txt"), "HTTP " + response.statusCode() + "\n" + document.text(), StandardCharsets.UTF_8);
    }
}
