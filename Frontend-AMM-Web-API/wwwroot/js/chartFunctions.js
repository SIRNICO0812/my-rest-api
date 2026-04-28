function OKMeldung() {
    var messageBox = document.getElementById("messageBox");

    messageBox.style.display = "block";
    setTimeout(function () {
        messageBox.style.display = "none";
    }, 5000);
}
function ERRORMeldung() {
    var errorBox = document.getElementById("errorBox");

    if (errorBox) {
        errorBox.style.display = "block";
        setTimeout(function () {
            errorBox.style.display = "none";
        }, 10000);
    }
}


function destroyChart(chartId) {
    if (window[chartId] && typeof window[chartId].destroy === "function") {
        window[chartId].destroy();
        window[chartId] = null; // Die Instanz nach dem Zerstören löschen
    }
}

var isDarkMode = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
var darkModeClass = document.documentElement.classList.contains('dark-mode');

if (darkModeClass) {
    isDarkMode = true;
}

var gridColor = isDarkMode ? 'rgb(200, 200, 200, 0.5)' : 'rgb(7, 25, 82, 0.5)';
var borderColor = isDarkMode ? 'rgb(255, 255, 255, 1)' : 'rgb(7, 25, 82, 1)';
var tickColor = isDarkMode ? 'rgb(255, 255, 255)' : 'rgb(7, 25, 82)';
var legendColor = isDarkMode ? 'rgb(255, 255, 255)' : 'rgb(7, 25, 82)';

/*var gridColor = isDarkMode ? 'rgba(0, 255, 170, 0.25)' : 'rgba(0, 0, 0, 0.1)';
var borderColor = isDarkMode ? 'rgba(0, 255, 170, 0.9)' : 'rgba(7, 25, 82, 0.9)';
var tickColor = isDarkMode ? 'rgba(255, 255, 255, 0.9)' : 'rgba(7, 25, 82, 0.9)';
var legendColor = isDarkMode ? 'rgba(0, 255, 255, 1)' : 'rgba(7, 25, 82, 0.9)';

var gridColor = isDarkMode ? 'rgba(255, 99, 132, 0.2)' : 'rgba(0, 0, 0, 0.1)';
var borderColor = isDarkMode ? 'rgba(255, 99, 132, 1)' : 'rgba(54, 162, 235, 1)';
var tickColor = isDarkMode ? 'rgba(255, 255, 255, 0.85)' : 'rgba(7, 25, 82, 0.9)';
var legendColor = isDarkMode ? 'rgba(255, 159, 64, 1)' : 'rgba(54, 162, 235, 0.9)';*/


function drawPieChart(chartId, chartData) {
    var ctx = document.getElementById(chartId).getContext('2d');

    // Vorherige Instanz löschen, falls vorhanden
    destroyChart(chartId);

    // Neues Diagramm erstellen
    window[chartId] = new Chart(ctx, {
        type: 'pie',
        data: chartData,
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: true,
                    position: 'right', // Position der Legende (oben: 'top', unten: 'bottom', links: 'left')
                    align: 'start', // Sorgt dafür, dass die Elemente vertikal ausgerichtet werden
                    labels: {
                        boxWidth: 15, // Größe der Farbboxen
                        padding: 10,  // Abstand zwischen den Elementen
                        color: legendColor
                    }
                }
            }
        }
    });
}

function drawBarChart(chartId, chartData) {
    var ctx = document.getElementById(chartId).getContext('2d');

    // Vorherige Instanz löschen, falls vorhanden
    destroyChart(chartId);

    // Neues Diagramm erstellen
    window[chartId] = new Chart(ctx, {
        type: 'bar',
        data: chartData,
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                x: {
                    grid: {
                        color: gridColor,
                        borderColor: borderColor,
                        tickColor: tickColor
                    },
                    ticks: {
                        color: tickColor
                    }
                },
                y: {
                    grid: {
                        color: gridColor,
                        borderColor: borderColor,
                        tickColor: tickColor
                    },
                    ticks: {
                        color: tickColor
                    }
                },
            },
            plugins: {
                legend: {
                    display: true,
                    position: 'top', // Position der Legende (oben: 'top', unten: 'bottom', links: 'left')
                    align: 'center', // Sorgt dafür, dass die Elemente vertikal ausgerichtet werden
                    labels: {
                        boxWidth: 15, // Größe der Farbboxen
                        padding: 10,  // Abstand zwischen den Elementen
                        color: legendColor
                    }
                }
            }
        }
    });
}


window.scrollLogToBottom = function(id) {
    const logBox = document.getElementById(id);
    if (logBox) {
        logBox.scrollTop = logBox.scrollHeight;
    }
};

window.scrollLogToBottomByClass = function (className) {
    const boxes = document.getElementsByClassName(className);
    if (boxes.length > 0) {
        const lastBox = boxes[boxes.length - 1]; // → die unterste Box
        lastBox.scrollTop = lastBox.scrollHeight;
    }
};


window.scrollLogToBottomVisible = function (className) {
    const boxes = document.getElementsByClassName(className);
    if (!boxes || boxes.length === 0) return;

    // Wähle das erste sichtbare Element (offsetParent != null => sichtbar)
    let target = null;
    for (let i = 0; i < boxes.length; i++) {
        const b = boxes[i];
        // offsetParent null = display:none or not in DOM flow
        if (b.offsetParent !== null && b.clientHeight > 0) {
            target = b;
            break;
        }
    }

    // Falls kein sichtbares Element gefunden, nimm das letzte als Fallback
    if (!target) target = boxes[boxes.length - 1];

    // Scroll to bottom
    target.scrollTop = target.scrollHeight;
};

window.downloadFile = (filename, contentType, base64Data) => {
    const link = document.createElement("a");
    link.href = `data:${contentType};base64,${base64Data}`;
    link.download = filename;
    link.click();
};
