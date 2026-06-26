function renderizarGrafico(canvasId, tipo, labels, dados, titulo) {
    const canvas = document.getElementById(canvasId);
    if (!canvas) return;

    const ctx = canvas.getContext('2d');
    new Chart(ctx, {
        type: tipo,
        data: {
            labels: labels,
            datasets: [{
                label: titulo,
                data: dados,
                backgroundColor: 'rgba(13, 110, 253, 0.75)',
                borderColor: 'rgba(13, 110, 253, 1)',
                borderWidth: 1
            }]
        },
        options: {
            indexAxis: tipo === 'bar' ? 'y' : 'x',
            responsive: true,
            plugins: {
                legend: { display: false },
                title: { display: false }
            },
            scales: {
                x: { beginAtZero: false, grid: { color: 'rgba(0,0,0,0.05)' } },
                y: { grid: { display: false } }
            }
        }
    });
}

const _chartsInstances = {};

function criarGraficoRanking(elementId, labels, dados) {
    const canvas = document.getElementById(elementId);
    if (!canvas) return;

    if (_chartsInstances[elementId]) {
        _chartsInstances[elementId].destroy();
        delete _chartsInstances[elementId];
    }

    const medalColors = ['#f5a623', '#adb5c7', '#cd7f32'];
    const barColors = labels.map((_, i) => i < 3 ? medalColors[i] : 'rgba(74,136,220,0.75)');
    const borderColors = labels.map((_, i) => i < 3 ? medalColors[i] : '#4a88dc');

    const ctx = canvas.getContext('2d');
    _chartsInstances[elementId] = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Pontuação FIFA',
                data: dados,
                backgroundColor: barColors,
                borderColor: borderColors,
                borderWidth: 1.5,
                borderRadius: 5,
                borderSkipped: false
            }]
        },
        options: {
            indexAxis: 'y',
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { display: false },
                tooltip: {
                    backgroundColor: '#1c2840',
                    borderColor: '#2e4470',
                    borderWidth: 1,
                    titleColor: '#f0f6ff',
                    bodyColor: '#9ab5d8',
                    callbacks: {
                        label: ctx => ` ${ctx.parsed.x.toLocaleString('pt-BR')} pts`
                    }
                }
            },
            scales: {
                x: {
                    min: 1600,
                    grid: { color: 'rgba(46,68,112,0.5)' },
                    ticks: {
                        color: '#9ab5d8',
                        font: { size: 11 },
                        callback: v => v.toLocaleString('pt-BR')
                    }
                },
                y: {
                    grid: { display: false },
                    ticks: { color: '#f0f6ff', font: { size: 12 } }
                }
            }
        }
    });
}

function destruirGrafico(elementId) {
    if (_chartsInstances[elementId]) {
        _chartsInstances[elementId].destroy();
        delete _chartsInstances[elementId];
    }
}
