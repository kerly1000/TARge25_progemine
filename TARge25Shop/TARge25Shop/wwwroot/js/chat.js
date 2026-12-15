//tuleb teha funktsioonid, mis kutsuvad vaates esile muutused nimedeks RecieveMessage ja see on seotud
//elementId messageList ja järgmine on seotud elementId-ga sendButton

//sendBottoni all on elementId-d userInput, messageInput ja sendMessage

"use strict";

    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .build();

    document.getElementById("sendButton").disabled = true;

    // Sõnumi vastuvõtmine
    connection.on("ReceiveMessage", function(user, message) {
        var li = document.createElement("li");

        li.textContent = user + ": " + message;

        document.getElementById("messageList").appendChild(li);
        li.textContext = `${user} says: ${message}`;
    });

    // Ühenduse loomine
    connection.start().then(function() {
        document.getElementById("sendButton").disabled = false;
    }).catch(function(err) {
        console.error(err.toString());
    });

    // Sõnumi saatmine
    document.getElementById("sendButton").addEventListener("click", function(event) {
        var user = document.getElementById("userInput").value;
        var message = document.getElementById("messageInput").value;

        connection.invoke("SendMessage", user, message).catch(function(err) {
            console.error(err.toString());
        });

        event.preventDefault();
    });