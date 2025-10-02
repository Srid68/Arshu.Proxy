<?php

require 'ApiMiddleware.php';
require 'ApiEndpoints.php';

// Get request details with fallbacks
$requestUri = $_SERVER['REQUEST_URI'] ?? '/';
$method = $_SERVER['REQUEST_METHOD'] ?? 'GET';
$queryString = $_SERVER['QUERY_STRING'] ?? '';

// Simple middleware simulation
$logger = new ApiMiddleware();
$logger->logRequest();

// Simple routing
$result = ApiEndpoints::mapEndpoints($method, $requestUri, $queryString);
http_response_code($result['status']);

if (isset($result['headers'])) {
    foreach ($result['headers'] as $key => $value) {
        if ($key !== 'transfer-encoding') {
            header("$key: $value");
        }
    }
}

if (is_array($result['body'])) {
    header('Content-Type: application/json');
    echo json_encode($result['body']);
} else {
    // For proxy responses, body is already the raw content
    echo $result['body'];
}

?>
