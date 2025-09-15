document.addEventListener('DOMContentLoaded', () => {
    const nameOverlay = document.getElementById('nameOverlay');
    const nameInput = document.getElementById('nameInput');
    const nameSave = document.getElementById('nameSave');
    const messagesList = document.getElementById('messagesList');
    const messageInput = document.getElementById('messageInput');
    const sendButton = document.getElementById('sendButton');

    let myName = localStorage.getItem('chatName');
    if (!myName) {
        nameOverlay.style.display = 'flex';
    } else {
        nameOverlay.style.display = 'none';
        markExistingMessages(myName);
    }

    nameSave.addEventListener('click', () => {
        const v = nameInput.value.trim();
        if (!v) return;
        myName = v;
        localStorage.setItem('chatName', myName);
        nameOverlay.style.display = 'none';
        markExistingMessages(myName);
    });

    function markExistingMessages(name) {
        Array.from(messagesList.querySelectorAll('.message')).forEach(li => {
            const n = li.getAttribute('data-name') || '';
            if (n === name) li.classList.add('me'); else li.classList.add('other');
        });
        messagesList.scrollTop = messagesList.scrollHeight;
    }

    // SignalR
    const connection = new signalR.HubConnectionBuilder().withUrl('/chatHub').build();

    connection.on('ReceiveMessage', (name, content) => {
        const li = document.createElement('li');
        li.className = 'message';
        li.setAttribute('data-name', name);
        li.innerHTML = `<span class="meta">${name}</span><div class="text">${content}</div>`;
        if (name === myName) li.classList.add('me'); else li.classList.add('other');
        messagesList.appendChild(li);
        messagesList.scrollTop = messagesList.scrollHeight;
    });

    connection.start().catch(err => console.error(err));

    sendButton.addEventListener('click', sendMsg);
    messageInput.addEventListener('keydown', (e) => {
        if (e.key === 'Enter') { e.preventDefault(); sendMsg(); }
    });

    function sendMsg() {
        const text = messageInput.value.trim();
        if (!text) return;
        if (!myName) { alert('Vui lòng nhập tên trước.'); return; }
        connection.invoke('SendMessage', myName, text).catch(err => console.error(err));
        messageInput.value = '';
    }
});