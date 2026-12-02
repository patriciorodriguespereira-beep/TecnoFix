document.querySelectorAll('[data-confirmar]').forEach(function (formulario) {
    formulario.addEventListener('submit', function (evento) {
        if (!window.confirm(formulario.dataset.confirmar)) evento.preventDefault();
    });
});
function actualizarTotales() {
    var total = 0;
    document.querySelectorAll('.fila-concepto').forEach(function (fila) {
        var cantidad = Number(fila.querySelector('[data-cantidad]').value) || 0;
        var precio = Number(fila.querySelector('[data-precio]').value) || 0;
        var subtotal = Math.round((cantidad * precio + Number.EPSILON) * 100) / 100;
        fila.querySelector('[data-subtotal]').textContent = 'S/ ' + subtotal.toFixed(2);
        total += subtotal;
    });
    var etiqueta = document.querySelector('[data-total]');
    if (etiqueta) etiqueta.textContent = 'S/ ' + total.toFixed(2);
}
document.querySelectorAll('[data-cantidad], [data-precio]').forEach(function (campo) { campo.addEventListener('input', actualizarTotales); });
actualizarTotales();
var botonAgregar = document.querySelector('[data-agregar]');
if (botonAgregar) botonAgregar.addEventListener('click', function () {
    var cuerpo = document.querySelector('#conceptos');
    var indice = cuerpo.querySelectorAll('tr').length;
    if (indice >= 30) return;
    var fila = cuerpo.querySelector('tr').cloneNode(true);
    fila.querySelectorAll('input').forEach(function (campo) {
        campo.name = 'Lineas[' + indice + '].' + campo.name.split('.').pop();
        campo.id = 'Lineas_' + indice + '__' + campo.name.split('.').pop();
        campo.value = '';
        campo.addEventListener('input', actualizarTotales);
    });
    fila.querySelector('[data-subtotal]').textContent = 'S/ 0.00';
    cuerpo.appendChild(fila);
});
var equipo = document.querySelector('#EquipoId');
if (equipo) {
    var mostrar = function () {
        document.querySelectorAll('[data-equipo-nuevo]').forEach(function (campo) {
            campo.classList.toggle('oculto', equipo.value !== '');
        });
    };
    equipo.addEventListener('change', mostrar);
    mostrar();
}
