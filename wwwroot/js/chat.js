// ================== GLOBAL STATE ==================
let connection = null;
let connected = false;
let joined = false;
let currentConversationId = null;

// ================== INIT CONNECTION ==================
function ensureConnection() {
    if (connection) return;

    connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/chat", {
            accessTokenFactory: () => localStorage.getItem("token")
        })
        .withAutomaticReconnect()
        .build();

    // 🔥 NHẬN TIN NHẮN REALTIME (CHỈ ĐĂNG KÝ 1 LẦN)
    connection.on("NewMessage", msg => {
        appendMessage(msg.senderName, msg.content);
    });

    // 🔥 XÁC NHẬN JOIN TỪ SERVER
    connection.on("Joined", cid => {
        joined = true;
        currentConversationId = cid;
        console.log("✅ Joined conversation:", cid);
    });

    connection.start()
        .then(() => {
            connected = true;
            console.log("✅ SignalR connected");
        })
        .catch(err => {
            console.error("❌ SignalR connect error:", err);
            alert(err.toString());
        });
}

// ================== JOIN ==================
function join() {
    ensureConnection();

    if (!connected) {
        alert("⏳ SignalR đang kết nối, thử lại sau 1–2 giây");
        return;
    }

    if (joined) {
        alert("⚠️ Bạn đã join conversation rồi");
        return;
    }

    const conversationId = document.getElementById("conversationId").value;
    if (!conversationId) {
        alert("❌ Chưa nhập ConversationId");
        return;
    }

    connection.invoke("JoinConversation", conversationId)
        .catch(err => alert(err.toString()));
}

// ================== SEND ==================
function send() {
    if (!connected) {
        alert("❌ SignalR chưa connected");
        return;
    }

    if (!joined) {
        alert("❌ Bạn chưa join conversation");
        return;
    }

    const text = document.getElementById("messageInput").value.trim();
    if (!text) return;

    connection.invoke("SendMessage", currentConversationId, text)
        .catch(err => alert(err.toString()));

    document.getElementById("messageInput").value = "";
}

// ================== UI ==================
function appendMessage(sender, content) {
    const box = document.getElementById("chatBox");
    const isMe = sender === "Nguyen Nhat Long"; // hoặc so sánh userId

    box.innerHTML += `
      <div class="message ${isMe ? "me" : "other"}">
          <div class="bubble">${content}</div>
      </div>
    `;
    box.scrollTop = box.scrollHeight;
}

