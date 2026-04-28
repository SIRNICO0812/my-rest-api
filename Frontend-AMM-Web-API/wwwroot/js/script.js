let lastIDJS = 0;
window.setLastIDInJS = function (lastID) {
	lastIDJS = lastID;
	//document.getElementById("AusgabeTest").innerHTML = "Erhaltener lastID-Wert aus C#: " + lastIDJS;
};

window.getDeviceType = () => {
	return window.innerWidth <= 1000 ? 'mobile' : 'desktop';
}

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

document.getElementById("IDNumber").addEventListener("input", ChangeButtons1);
function ChangeButtons1() {
	let IdNumber = document.getElementById("IDNumber").value;
	//let InnerHtmlId = document.getElementById("InnerHtmlId").value;
	document.getElementById("AusgabeTest").innerHTML = "IdNumber: " + IdNumber + "; lastIDJS: " + lastIDJS; //Kann man dann weg geben

	if (IdNumber <= lastIDJS) {
		document.getElementById("GETBestellungen").classList.remove("Hide");
		document.getElementById("POSTBestellungen").classList.add("Hide");
		document.getElementById("PUTBestellungen").classList.add("Hide");
		document.getElementById("DELETEBestellungen").classList.add("Hide");
		document.getElementById("AusgabeTest").innerHTML = "Es exisitert schon: IdNumber: " + IdNumber + "; lastIDJS: " + lastIDJS; //Kann man dann weg geben
	} else {
		document.getElementById("GETBestellungen").classList.add("Hide");
		document.getElementById("POSTBestellungen").classList.remove("Hide");
		document.getElementById("PUTBestellungen").classList.add("Hide");
		document.getElementById("DELETEBestellungen").classList.add("Hide");
		document.getElementById("AusgabeTest").innerHTML = "Es exisitert noch nicht: IdNumber: " + IdNumber + "; lastIDJS: " + lastIDJS; //Kann man dann weg geben
	}
};

document.getElementById("GETBestellungen").addEventListener("click", ChangeButtons2);
function ChangeButtons2() {
	document.getElementById("PUTBestellungen").classList.remove("Hide");
	document.getElementById("DELETEBestellungen").classList.remove("Hide");
};

document.getElementById("HeaderLogout").addEventListener("click", Abmelden);
/*function Abmelden() {
	alert("Sie haben sich erfolgreich Abgemeldet!");
};*/


// JavaScript, um die Breite des fixierten Bereichs an die Breite des Buttons anzupassen
function highlightRow(row) {
	// Entferne die Klasse 'selected-row' von allen Zeilen
	const rows = document.querySelectorAll("tr");
	rows.forEach(r => r.classList.remove("selected-row"));

	// Füge die Klasse 'selected-row' zur geklickten Zeile hinzu
	row.classList.add("selected-row");
};


function StartseiteAnsicht() {

	document.getElementById("testjavascript").innerHTML = "JavaScript wird angewendet."; 

	//Dann es so machen wenn API erreichbar, komm ich auf die anderen Seiten, wenn nicht sind die seiten ausgegraut bzw nicht anklickbar bzw hidden
	/*let Abteilung = document.getElementById("LogoutBereichAbteilung").textContent;
	document.getElementById("AnmeldeseiteAnsicht").classList.add("Hide");

	if (Abteilung === 'Rolle: "Admin"') {
		document.getElementById("AnsichtAdmin").classList.remove("Hide");
		document.getElementById("AnsichtEinkauf").classList.remove("Hide");
		document.getElementById("AnsichtOffice").classList.remove("Hide");
		document.getElementById("AnsichtPerosnal").classList.remove("Hide");
		document.getElementById("AnsichtRW").classList.remove("Hide");
		document.getElementById("AnsichtVerkauf").classList.remove("Hide");

		document.getElementById("Startseite").classList.remove("Hide");
		document.getElementById("UserVerwaltungAnsicht").classList.remove("Hide");
		document.getElementById("UserInfoAnsicht").classList.remove("Hide");
		document.getElementById("AufgabenCheck").classList.remove("Hide");
		document.getElementById("EKBestellungAnsicht").classList.remove("Hide");
		document.getElementById("EKRechnungAnsicht").classList.remove("Hide");
		document.getElementById("EKLieferantAnsicht").classList.remove("Hide");
		document.getElementById("AufgabenAnsicht").classList.remove("Hide");
		document.getElementById("OBestellungAnsicht").classList.remove("Hide");
		document.getElementById("ORechnungAnsicht").classList.remove("Hide");
		document.getElementById("PersonalAnsicht").classList.remove("Hide");
		document.getElementById("RWEinkaufAnsicht").classList.remove("Hide");
		document.getElementById("RWVerkaufAnsicht").classList.remove("Hide");
		document.getElementById("RWPersonalAnsicht").classList.remove("Hide");
		document.getElementById("VerkaufAnsicht").classList.remove("Hide");
		document.getElementById("VKKundeAnsicht").classList.remove("Hide");
	} else {
		document.getElementById("AnsichtAdmin").classList.add("Hide");
		document.getElementById("AnsichtEinkauf").classList.add("Hide");
		document.getElementById("AnsichtOffice").classList.add("Hide");
		document.getElementById("AnsichtPerosnal").classList.add("Hide");
		document.getElementById("AnsichtRW").classList.add("Hide");
		document.getElementById("AnsichtVerkauf").classList.add("Hide");

		document.getElementById("UserVerwaltungAnsicht").classList.add("Hide");
		document.getElementById("UserInfoAnsicht").classList.add("Hide");
		document.getElementById("AufgabenCheck").classList.add("Hide");
		document.getElementById("EKBestellungAnsicht").classList.add("Hide");
		document.getElementById("EKRechnungAnsicht").classList.add("Hide");
		document.getElementById("EKLieferantAnsicht").classList.add("Hide");
		document.getElementById("AufgabenAnsicht").classList.add("Hide");
		document.getElementById("OBestellungAnsicht").classList.add("Hide");
		document.getElementById("ORechnungAnsicht").classList.add("Hide");
		document.getElementById("PersonalAnsicht").classList.add("Hide");
		document.getElementById("RWEinkaufAnsicht").classList.add("Hide");
		document.getElementById("RWVerkaufAnsicht").classList.add("Hide");
		document.getElementById("RWPersonalAnsicht").classList.add("Hide");
		document.getElementById("VerkaufAnsicht").classList.add("Hide");
		document.getElementById("VKKundeAnsicht").classList.add("Hide");*/
	}
}

