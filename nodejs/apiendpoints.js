const express = require('express');
const { createProxyMiddleware } = require('http-proxy-middleware');

const router = express.Router();

const internalProxyHost = 'flyarshudata.arshucs.com';
const internalWebProxyUrl = `https://${internalProxyHost}`;
const internalWSProxyUrl = `wss://${internalProxyHost}`;

const proxyOptions = {
  target: internalWebProxyUrl,
  changeOrigin: true,
  ws: true, // Enable WebSocket proxy
  onProxyReq: (proxyReq, req, res) => {
    // Copy headers if needed
  },
  onProxyRes: (proxyRes, req, res) => {
    // Handle response
  }
};

// Proxy all requests to root
router.use('/', createProxyMiddleware(proxyOptions));

// Specific routes if needed, but since proxying all, this covers it

module.exports = router;
