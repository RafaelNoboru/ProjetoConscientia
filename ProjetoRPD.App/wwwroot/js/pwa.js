(function () {
    if (!('serviceWorker' in navigator)) return;

    const INTERVALO_VERIFICACAO = 30 * 60 * 1000;
    const tinhaControlador = !!navigator.serviceWorker.controller;
    let recarregando = false;

    navigator.serviceWorker.addEventListener('controllerchange', function () {
        if (!tinhaControlador || recarregando) return;
        recarregando = true;
        window.location.reload();
    });

    navigator.serviceWorker.register('service-worker.js', { updateViaCache: 'none' }).then(function (reg) {
        if (reg.waiting && navigator.serviceWorker.controller) {
            reg.waiting.postMessage('SKIP_WAITING');
        }

        reg.addEventListener('updatefound', function () {
            const novo = reg.installing;
            if (!novo) return;
            novo.addEventListener('statechange', function () {
                if (novo.state === 'installed' && navigator.serviceWorker.controller) {
                    mostrarAviso(novo);
                }
            });
        });

        const verificar = function () { reg.update().catch(function () { }); };

        document.addEventListener('visibilitychange', function () {
            if (document.visibilityState === 'visible') verificar();
        });
        setInterval(verificar, INTERVALO_VERIFICACAO);
    });

    function mostrarAviso(worker) {
        if (document.getElementById('pwa-atualizacao')) return;

        const aviso = document.createElement('div');
        aviso.id = 'pwa-atualizacao';
        aviso.setAttribute('role', 'status');
        aviso.innerHTML =
            '<span>Nova versão disponível.</span>' +
            '<button type="button">Atualizar</button>';

        aviso.querySelector('button').addEventListener('click', function () {
            this.disabled = true;
            this.textContent = 'Atualizando...';
            worker.postMessage('SKIP_WAITING');
        });

        document.body.appendChild(aviso);
    }
})();
