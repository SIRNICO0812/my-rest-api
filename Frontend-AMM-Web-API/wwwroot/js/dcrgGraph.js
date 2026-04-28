/*window.DCRG = {
    network: null,

    init: function (dotNetObj, nodes, edges) {
        const container = document.getElementById('dcrgNetwork');
        if (!container) { console.error("Container not found!"); return; }

        const jobColorMap = {};
        let colorIndex = 0;

        const colorPalette = [
            "#e74c3c", // rot
            "#3498db", // blau
            "#5e3ab8", // violett
            "#f1c40f", // gelb
            "#1abc9c", // türkis
            "#e67e22", // orange Schwarze Organisation!!!
            "#9b59b6", // lila
            "#2ecc71", // grün
            "#16a085", // dunkles türkis
            "#2980b9", // dunkles blau
            "#c0392b", // dunkelrot
            "#8e44ad", // dunkelviolett
            "#27ae60", // dunkelgrün
            "#d35400", // dunkles orange
            "#7f8c8d", // grau
            "#34495e", // dunkelgrau/blau
            "#f39c12"  // gold
        ];


        nodes.forEach(node => {
            if (!jobColorMap[node.job]) {
                jobColorMap[node.job] = colorPalette[colorIndex % colorPalette.length];
                colorIndex++;
            }

            node.color = jobColorMap[node.job];
        });

        // Füge Node-Farben hinzu
        /*nodes.forEach(node => {
            //Da muss ich alle JOBS einzeln einfügen --> wäre gescheit zum überarbeiten!
            if (node.job === "Schülerdetektiv:in") node.color = "#5e3ab8"; // blau
            else if (node.job === "Schüler:in") node.color = "#e74c3c"; // rot
            else if (node.job === "Polizist:in") node.color = "#3498db"; // blau
            else node.color = "#2ecc71"; // grün
        });/

        const data = { nodes: new vis.DataSet(nodes), edges: new vis.DataSet(edges) };

        const options = {
            nodes: { shape: 'dot', size: 20, font: { size: 14, color: '#fff' } },
            edges: { smooth: true, color: { color: '#aaa' } },
            physics: { stabilization: false },
            interaction: { hover: true, tooltipDelay: 200 }
        };

        this.network = new vis.Network(container, data, options);

        this.network.on("click", function (params) {
            if (params.nodes.length > 0) {
                dotNetObj.invokeMethodAsync("OnNodeClicked", params.nodes[0]);
            }
        });
    }
};*/


window.DCRG = {
    network: null,

    init: function (dotNetObj, nodes, edges) {
        const container = document.getElementById('dcrgNetwork');
        if (!container) {
            console.error("Container not found!");
            return;
        }

        const data = {
            nodes: new vis.DataSet(nodes), // ← Farbe kommt aus C#
            edges: new vis.DataSet(edges)
        };

        const options = {
            nodes: {
                shape: 'dot',
                size: 20,
                font: { size: 14, color: '#fff' },
                color: {
                    border: '#cccccc',   // grauer Rand
                    background: undefined, // wird automatisch aus node.color genommen
                    highlight: {
                        border: '#888888',
                        background: undefined
                    }
                }
            },
            edges: {
                smooth: true,
                color: { color: '#aaa' }
            },
            physics: { stabilization: false },
            interaction: { hover: true, tooltipDelay: 200 }
        };

        this.network = new vis.Network(container, data, options);

        this.network.on("click", function (params) {
            if (params.nodes.length > 0) {
                dotNetObj.invokeMethodAsync("OnNodeClicked", params.nodes[0]);
            }
        });
    }
};
