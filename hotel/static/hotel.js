"use strict";
document.querySelectorAll("form[data-confirm]").forEach(form => form.addEventListener("submit", event => {
  if (!window.confirm(form.dataset.confirm)) event.preventDefault();
}));
document.querySelectorAll("[data-print]").forEach(button => button.addEventListener("click", () => window.print()));
const booking = document.querySelector("#booking-form");
if (booking) {
  const update = () => {
    const room = document.querySelector("#room-select");
    const rate = Number(room.selectedOptions[0]?.dataset.rate || 0);
    const start = Date.parse(booking.elements.fecha_entrada.value + "T00:00:00Z");
    const end = Date.parse(booking.elements.fecha_salida.value + "T00:00:00Z");
    const nights = Math.round((end - start) / 86400000);
    const discount = Number(booking.elements.descuento.value || 0);
    const summary = document.querySelector("#booking-summary");
    if (!rate || !Number.isFinite(nights) || nights <= 0) {
      summary.textContent = "Seleccione habitación para ver el total estimado."; return;
    }
    const subtotal = Math.round(rate * 100) * nights;
    const tax = Math.round(subtotal * .07);
    const total = Math.max(0, subtotal + tax - Math.round(discount * 100));
    const money = cents => "B/. " + (cents / 100).toLocaleString("es-PA",{minimumFractionDigits:2,maximumFractionDigits:2});
    summary.textContent = `${nights} noche(s) · Hospedaje ${money(subtotal)} · Impuesto ${money(tax)} · Descuento ${money(Math.round(discount*100))} · Total estimado ${money(total)}`;
  };
  booking.addEventListener("input",update); booking.addEventListener("change",update); update();
}
