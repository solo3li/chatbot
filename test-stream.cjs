const https = require('https');

const data = JSON.stringify({
  contents: [{
    parts: [{ text: 'Write a short poem about a cat.' }]
  }]
});

const options = {
  hostname: 'generativelanguage.googleapis.com',
  path: '/v1beta/models/gemini-flash-latest:streamGenerateContent?key=AIzaSyB_uZvJnylXCtNW51ISVJV1HboA5p1hHWU',
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Content-Length': data.length
  }
};

const req = https.request(options, (res) => {
  console.log('Status Code:', res.statusCode);
  res.on('data', (chunk) => {
    console.log('--- CHUNK START ---');
    console.log(chunk.toString());
    console.log('--- CHUNK END ---');
  });
  res.on('end', () => {
    console.log('Stream ended.');
  });
});

req.on('error', (e) => console.error(e));
req.write(data);
req.end();
