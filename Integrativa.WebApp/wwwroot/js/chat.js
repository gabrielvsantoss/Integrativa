document.addEventListener("DOMContentLoaded", () => {
    const input = document.querySelector(".chat-input input");
    const button = document.querySelector(".chat-input button");
    const messages = document.querySelector(".chat-messages");

    button.addEventListener("click", () => {
        const text = input.value.trim();
        if (!text) return;

        const msg = document.createElement("div");
        msg.classList.add("message", "sent");
        msg.innerHTML = `<div class="meta">Agora</div><div class="bubble">${text}</div>`;
        messages.appendChild(msg);
        input.value = "";
        messages.scrollTop = messages.scrollHeight;
    });
});
