/* Detalle dinamico de las entradas y salidas de almacen.
   Agrega y quita lineas, calcula subtotales y total, y al enviar vuelve a
   numerar las filas (Items[0], Items[1]...) para que el servidor las reciba
   sin huecos. La validacion definitiva siempre se hace en el servidor. */
(function () {
    var cuerpo = document.getElementById('cuerpoDetalle');
    var plantilla = document.getElementById('plantillaFila');
    var formulario = document.getElementById('formMovimiento');
    var botonAgregar = document.getElementById('btnAgregarFila');
    var aviso = document.getElementById('errorDetalle');
    var totalEtiqueta = document.getElementById('totalEntrada');
    var conPrecio = formulario.getAttribute('data-con-precio') === 'true';

    function numero(texto) {
        var n = parseFloat(texto);
        return isNaN(n) ? 0 : n;
    }

    function filas() {
        return Array.prototype.slice.call(cuerpo.querySelectorAll('tr.fila-detalle'));
    }

    function dinero(valor) {
        return 'S/ ' + valor.toFixed(2);
    }

    // Subtotal de la fila y total general (solo entradas).
    function recalcular() {
        if (!conPrecio) { return; }
        var total = 0;
        filas().forEach(function (fila) {
            var sub = numero(fila.querySelector('.in-cantidad').value) * numero(fila.querySelector('.in-precio').value);
            fila.querySelector('.celda-subtotal').textContent = dinero(sub);
            total += sub;
        });
        totalEtiqueta.textContent = dinero(total);
    }

    // Salidas: muestra el stock del articulo elegido y limita la cantidad a ese stock.
    function actualizarStock(fila) {
        var celda = fila.querySelector('.celda-stock');
        if (!celda) { return; }
        var opcion = fila.querySelector('.sel-articulo').selectedOptions[0];
        var cantidad = fila.querySelector('.in-cantidad');
        if (opcion && opcion.value !== '0') {
            var stock = opcion.getAttribute('data-stock');
            celda.textContent = stock;
            cantidad.max = stock;
        } else {
            celda.textContent = '-';
            cantidad.removeAttribute('max');
        }
    }

    function agregarFila() {
        var cantidadActual = filas().length;
        cuerpo.insertAdjacentHTML('beforeend', plantilla.innerHTML.replace(/__i__/g, cantidadActual));
        recalcular();
    }

    cuerpo.addEventListener('change', function (e) {
        var fila = e.target.closest('tr.fila-detalle');
        if (!fila) { return; }
        if (e.target.classList.contains('sel-articulo')) {
            var opcion = e.target.selectedOptions[0];
            if (conPrecio && opcion && opcion.value !== '0') {
                fila.querySelector('.in-precio').value = opcion.getAttribute('data-precio');
            }
            actualizarStock(fila);
        }
        recalcular();
    });

    cuerpo.addEventListener('input', recalcular);

    cuerpo.addEventListener('click', function (e) {
        var boton = e.target.closest('.btn-quitar');
        if (!boton) { return; }
        var fila = boton.closest('tr.fila-detalle');
        if (filas().length === 1) {
            // Siempre debe quedar una linea: se limpia en vez de quitarla.
            fila.querySelector('.sel-articulo').value = '0';
            fila.querySelector('.in-cantidad').value = '';
            actualizarStock(fila);
        } else {
            fila.parentNode.removeChild(fila);
        }
        recalcular();
    });

    botonAgregar.addEventListener('click', agregarFila);

    formulario.addEventListener('submit', function (e) {
        var mensajes = [];
        var lista = filas();
        lista.forEach(function (fila, k) {
            var sel = fila.querySelector('.sel-articulo');
            var cant = numero(fila.querySelector('.in-cantidad').value);
            if (sel.value === '0') { mensajes.push('Linea ' + (k + 1) + ': seleccione el articulo.'); }
            else if (cant < 1) { mensajes.push('Linea ' + (k + 1) + ': la cantidad debe ser mayor que cero.'); }
        });

        if (mensajes.length > 0) {
            e.preventDefault();
            aviso.innerHTML = '';
            mensajes.forEach(function (m) {
                var p = document.createElement('div');
                p.textContent = m;
                aviso.appendChild(p);
            });
            aviso.classList.remove('d-none');
            return;
        }

        // Renumera las filas para que lleguen como Items[0], Items[1], ...
        lista.forEach(function (fila, k) {
            Array.prototype.forEach.call(fila.querySelectorAll('[name]'), function (campo) {
                campo.name = campo.name.replace(/Items\[[^\]]*\]/, 'Items[' + k + ']');
            });
        });
    });

    filas().forEach(actualizarStock);
    recalcular();
})();
