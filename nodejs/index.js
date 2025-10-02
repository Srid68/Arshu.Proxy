const express = require('express');
const apiMiddleware = require('./apimiddleware');
const endpoints = require('./apiendpoints');

const app = express();

app.use(apiMiddleware);
app.use('/', endpoints);

app.listen(8083, () => {
  console.log('Node.js API listening on port 8083');
});
