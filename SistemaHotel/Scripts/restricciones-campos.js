(function () {
    "use strict";

    var rules = [
        {
            ids: [
                "txtNombre", "txtApellido", "txtPrimerNombre", "txtSegundoNombre",
                "txtPrimerApellido", "txtSegundoApellido", "txtResCliente",
                "txtHistCliente", "txtNombreServicio"
            ],
            inputMode: "text",
            title: "Solo se permiten letras y espacios.",
            clean: function (value) {
                return value.replace(/[^A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]/g, "");
            }
        },
        {
            ids: ["txtNombreUsuario", "txtUsuario"],
            inputMode: "text",
            title: "Solo se permiten letras, números, punto, guion bajo y guion.",
            clean: function (value) {
                return value.replace(/[^A-Za-z0-9._-]/g, "");
            }
        },
        {
            ids: ["txtDocumento", "txtDocumentoIdentidad", "txtNumeroHabitacion", "txtResHabitacion"],
            inputMode: "text",
            title: "Solo se permiten letras, números y guion.",
            clean: function (value) {
                if (getElementByServerId("txtDocumento") && getDocumentType() === "PAS") {
                    return value.replace(/[^A-Za-z0-9]/g, "").slice(0, 15);
                }

                return value.replace(/[^A-Za-z0-9-]/g, "");
            }
        },
        {
            ids: ["txtTelefono"],
            inputMode: "tel",
            title: "Solo se permiten números y caracteres propios de teléfono.",
            clean: function (value) {
                return value.replace(/[^0-9+\-\s()]/g, "");
            }
        },
        {
            ids: ["txtCapacidad", "txtCantidadHuespedes", "txtCantidad"],
            inputMode: "numeric",
            title: "Solo se permiten números enteros.",
            clean: function (value) {
                return value.replace(/\D/g, "");
            }
        },
        {
            ids: [
                "txtPrecioNoche", "txtPrecio", "txtMonto", "txtDescuento",
                "txtTarifaNoche", "txtPrecioUnitario"
            ],
            inputMode: "decimal",
            title: "Solo se permiten números con hasta dos decimales.",
            clean: cleanMoney
        },
        {
            ids: ["txtCorreo"],
            inputMode: "email",
            title: "Ingrese un correo válido.",
            clean: function (value) {
                return value.replace(/[^A-Za-z0-9@._+\-]/g, "");
            }
        },
        {
            ids: ["txtDireccion", "txtObservaciones", "txtDescripcion", "txtJustificacion"],
            inputMode: "text",
            title: "No se permiten los caracteres < ni >.",
            clean: function (value) {
                return value.replace(/[<>]/g, "");
            }
        }
    ];

    function cleanMoney(value) {
        var normalized = value.replace(/,/g, ".").replace(/[^0-9.]/g, "");
        var firstDot = normalized.indexOf(".");

        if (firstDot !== -1) {
            normalized =
                normalized.slice(0, firstDot + 1) +
                normalized.slice(firstDot + 1).replace(/\./g, "");
        }

        var parts = normalized.split(".");
        if (parts.length > 1) {
            parts[1] = parts[1].slice(0, 2);
            normalized = parts[0] + "." + parts[1];
        }

        return normalized;
    }

    function isControlKey(event) {
        return event.ctrlKey ||
            event.metaKey ||
            event.altKey ||
            event.key.length > 1;
    }

    function findRule(input) {
        var id = input.id || "";

        for (var i = 0; i < rules.length; i++) {
            for (var j = 0; j < rules[i].ids.length; j++) {
                if (id === rules[i].ids[j] || id.endsWith("_" + rules[i].ids[j])) {
                    return rules[i];
                }
            }
        }

        return null;
    }

    function applyRule(input, rule) {
        if (!input || input.dataset.restriccionesAplicadas === "true") {
            return;
        }

        input.dataset.restriccionesAplicadas = "true";
        input.setAttribute("inputmode", rule.inputMode);
        input.setAttribute("title", rule.title);
        input.setAttribute("autocomplete", "off");

        if (rule.inputMode === "decimal") {
            input.setAttribute("step", "0.01");
            input.setAttribute("min", "0");
        }

        input.addEventListener("keydown", function (event) {
            if (isControlKey(event)) {
                return;
            }

            var start = input.selectionStart || 0;
            var end = input.selectionEnd || 0;
            var nextValue = input.value.slice(0, start) + event.key + input.value.slice(end);

            if (rule.clean(nextValue) !== nextValue) {
                event.preventDefault();
            }
        });

        input.addEventListener("input", function () {
            var cleaned = trimToMaxLength(input, rule.clean(input.value));
            if (input.value !== cleaned) {
                var position = input.selectionStart || cleaned.length;
                input.value = cleaned;
                input.setSelectionRange(Math.min(position, cleaned.length), Math.min(position, cleaned.length));
            }
        });

        input.addEventListener("paste", function (event) {
            event.preventDefault();

            var text = (event.clipboardData || window.clipboardData).getData("text");
            var start = input.selectionStart || 0;
            var end = input.selectionEnd || 0;
            var nextValue = input.value.slice(0, start) + text + input.value.slice(end);
            var cleaned = trimToMaxLength(input, rule.clean(nextValue));

            input.value = cleaned;
            input.dispatchEvent(new Event("input", { bubbles: true }));
        });

        input.value = rule.clean(input.value);
    }

    function applyRestrictions() {
        var inputs = document.querySelectorAll("input[type='text'], input[type='number'], input[type='email'], textarea");

        for (var i = 0; i < inputs.length; i++) {
            var rule = findRule(inputs[i]);
            if (rule) {
                applyRule(inputs[i], rule);
            }
        }

        configureDocumentType();
    }

    function trimToMaxLength(input, value) {
        var maxLength = parseInt(input.getAttribute("maxlength"), 10);

        if (!isNaN(maxLength) && maxLength > 0) {
            return value.slice(0, maxLength);
        }

        return value;
    }

    function getElementByServerId(serverId) {
        var elements = document.querySelectorAll("[id$='_" + serverId + "'], #" + serverId);
        return elements.length ? elements[0] : null;
    }

    function getDocumentType() {
        var selector = getElementByServerId("ddlTipoDocumento");
        return selector ? selector.value : "";
    }

    function configureDocumentType() {
        var selector = getElementByServerId("ddlTipoDocumento");
        var documentInput = getElementByServerId("txtDocumento");

        if (!selector || !documentInput || selector.dataset.restriccionesDocumento === "true") {
            if (selector && documentInput) {
                applyDocumentTypeSettings(selector, documentInput);
            }
            return;
        }

        selector.dataset.restriccionesDocumento = "true";
        selector.addEventListener("change", function () {
            documentInput.value = "";
            applyDocumentTypeSettings(selector, documentInput);
            documentInput.focus();
        });

        applyDocumentTypeSettings(selector, documentInput);
    }

    function applyDocumentTypeSettings(selector, documentInput) {
        if (selector.value === "PAS") {
            documentInput.setAttribute("maxlength", "15");
            documentInput.setAttribute("placeholder", "Ejemplo: PA123456");
            documentInput.setAttribute("title", "Pasaporte: solo letras y números, máximo 15 caracteres.");
        } else {
            documentInput.setAttribute("maxlength", "20");
            documentInput.setAttribute("placeholder", "Ejemplo: 8-123-456");
            documentInput.setAttribute("title", "Cédula: letras, números y guiones, máximo 20 caracteres.");
        }

        var rule = findRule(documentInput);
        if (rule) {
            documentInput.value = trimToMaxLength(documentInput, rule.clean(documentInput.value));
        }
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", applyRestrictions);
    } else {
        applyRestrictions();
    }

    if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(applyRestrictions);
    }
})();
