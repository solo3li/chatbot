const https = require('https');

const data = JSON.stringify({
  contents: [{
    parts: [{ text: 'Hello, are you active?' }]
  }]
});

const options = {
  hostname: 'generativelanguage.googleapis.com',
  path: '/v1beta/models/gemini-flash-latest:generateContent?key=AIzaSyB_uZvJnylXCtNW51ISVJV1HboA5p1hHWU',
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Content-Length': data.length
  }
};

const req = https.request(options, (res) => {
  let body = '';
  res.on('data', (chunk) => body += chunk);
  res.on('end', () => {
    console.log('Status Code:', res.statusCode);
    if (res.statusCode === 200) {
        console.log('API Key is VALID!');
        const json = JSON.parse(body);
        console.log('Response:', json.candidates[0].content.parts[0].text.trim());
    } else {
        console.log('API Key Check FAILED!');
        console.log('Body:', body);
    }
  });
});

req.on('error', (e) => console.error(e));
req.write(data);
req.end();
