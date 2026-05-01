const https = require('https');

const data = JSON.stringify({
  contents: [{
    parts: [{ text: 'Hi' }]
  }]
});

const options = {
  hostname: 'generativelanguage.googleapis.com',
  path: '/v1beta/models/gemini-flash-latest:streamGenerateContent?alt=sse&key=AIzaSyB_uZvJnylXCtNW51ISVJV1HboA5p1hHWU',
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Content-Length': data.length
  }
};

const req = https.request(options, (res) => {
  console.log('Status Code:', res.statusCode);
  res.on('data', (chunk) => {
    console.log(chunk.toString());
  });
});

req.on('error', (e) => console.error(e));
req.write(data);
req.end();
