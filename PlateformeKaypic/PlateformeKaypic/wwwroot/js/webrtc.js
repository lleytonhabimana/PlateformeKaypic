"use strict";
console.log("webrtc.js loaded");

var connection = new signalR.HubConnectionBuilder()
    .withUrl("/WebRTCHub")
    .build();

const configuration = {
    iceServers: [{ urls: "stun:stun.l.google.com:19302" }]
};

let peerConn = null;
let localStream = null;
let myRoomId = null;
let isInitiator = false;
let hasRoomJoined = false;
let isMediaReady = false;

/* ========= DOM ========= */

const localVideo = document.getElementById("localVideo");
const remoteVideo = document.getElementById("remoteVideo");
const connectionStatusMessage = document.getElementById("connectionStatusMessage");

/* ========= MEDIA ========= */

navigator.mediaDevices.getUserMedia({ audio: true, video: true })
    .then(stream => {
        localStream = stream;
        localVideo.srcObject = stream;
        localVideo.muted = true;
        localVideo.play();

        isMediaReady = true;
        console.log("Media ready");
    })
    .catch(err => alert("Camera error: " + err.message));
/* ========= ROOMS UI ========= */

const roomNameTxt = document.getElementById("roomNameTxt");
const createRoomBtn = document.getElementById("createRoomBtn");
const roomTable = $("#roomTable").DataTable({
    columns: [
        { data: "RoomId", width: "30%" },
        { data: "Name", width: "50%" },
        {
            data: "Button",
            width: "20%",
            orderable: false,
            searchable: false,
            render: data => data
        }
    ],
    searching: false,
    lengthChange: false,
    language: { emptyTable: "No room available" }
});

// Recevoir la liste des rooms
connection.on("updateRoom", function (data) {
    console.log("updateRoom received:", data);
    const rooms = JSON.parse(data);
    roomTable.clear().rows.add(rooms).draw();
});

// Bouton CREATE
$(createRoomBtn).click(function () {
    console.log("Create clicked");

    const name = roomNameTxt.value.trim();
    if (!name) {
        alert("Room name required");
        return;
    }

    connection.invoke("CreateRoom", name)
        .catch(err => console.error(err.toString()));
});

// Bouton JOIN
$("#roomTable tbody").on("click", "button", function () {
    if (hasRoomJoined) {
        alert("You already joined a room. Open a new tab.");
        return;
    }

    const data = roomTable
        .row($(this).parents("tr"))
        .data();

    console.log("Joining room:", data.RoomId);

    connection.invoke("Join", data.RoomId)
        .catch(err => console.error(err.toString()));
});


/* ========= SIGNALR ========= */

connection.start().then(() => {
    connection.invoke("GetRoomInfo");
});

connection.on("created", roomId => {
    myRoomId = roomId;
    isInitiator = true;
    hasRoomJoined = true;

    localVideo.classList.add("video-small");
    remoteVideo.classList.add("video-main");
});

connection.on("joined", roomId => {
    myRoomId = roomId;
    isInitiator = false;
    hasRoomJoined = true;
        localVideo.classList.add("video-small");
    remoteVideo.classList.add("video-main");

});

connection.on("ready", () => {
    console.log("Received ready");

    if (!isMediaReady) {
        console.warn("Camera not ready yet");
        return;
    }
 
    createPeerConnection();
});

connection.on("message", message => {
    signalingMessageCallback(message);
});

connection.on("bye", () => cleanup());

function sendMessage(msg) {
    connection.invoke("SendMessage", myRoomId, msg);
}

/* ========= WEBRTC ========= */


function createPeerConnection() {
    if (peerConn) return;

    peerConn = new RTCPeerConnection(configuration);

    localStream.getTracks().forEach(t =>
        peerConn.addTrack(t, localStream)
    );

    peerConn.ontrack = e => {
        remoteVideo.srcObject = e.streams[0];
    };

    peerConn.onicecandidate = e => {
        if (e.candidate) {
            sendMessage({ type: "candidate", candidate: e.candidate });
        }
    };

    if (isInitiator) {
        peerConn.createOffer()
            .then(d => peerConn.setLocalDescription(d))
            .then(() => sendMessage(peerConn.localDescription));
    }
}


function signalingMessageCallback(message) {
    if (!peerConn) createPeerConnection();

    if (message.type === "offer") {
        peerConn.setRemoteDescription(message)
            .then(() => peerConn.createAnswer())
            .then(d => peerConn.setLocalDescription(d))
            .then(() => sendMessage(peerConn.localDescription));
    }
    else if (message.type === "answer") {
        peerConn.setRemoteDescription(message);
    }
    else if (message.type === "candidate") {
        peerConn.addIceCandidate(message.candidate);
    }
}

/* ========= CLEANUP ========= */


function cleanup() {
    try { peerConn?.close(); } catch { }
    peerConn = null;

    myRoomId = null;
    hasRoomJoined = false;
    isInitiator = false;
}
