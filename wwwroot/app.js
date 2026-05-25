let recipients = [];

async function loadRecipients() {

    try {

        const response =
            await fetch('/api/mail/recipients');

        const data = await response.json();

        recipients = data
            .map(x => x.email)
            .filter(x => x && x.trim() !== '');

        document.getElementById('recipientList').innerHTML =
            recipients.join('<br>');

        console.log("Recipients Loaded:", recipients);
    }
    catch (err) {

        console.error(err);

        document.getElementById('message').innerText =
            'Failed loading recipients';
    }
}

async function sendMail() {

    try {

        const subject =
            document.getElementById('subject').value;

        const body =
            document.getElementById('body').value;

        const response = await fetch('/api/mail/send', {

            method: 'POST',

            headers: {
                'Content-Type': 'application/json'
            },

            body: JSON.stringify({
                recipients,
                subject,
                body
            })
        });

        const result = await response.json();

        console.log(result);

        document.getElementById('message').innerText =
            result.message;
    }
    catch (err) {

        console.error(err);

        document.getElementById('message').innerText =
            'Mail send failed';
    }
}

loadRecipients();