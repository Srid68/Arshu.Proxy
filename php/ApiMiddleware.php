<?php

class ApiMiddleware {
    public function logRequest() {
        $method = $_SERVER['REQUEST_METHOD'] ?? 'UNKNOWN';
        $uri = $_SERVER['REQUEST_URI'] ?? 'UNKNOWN';
        // Buffer the output to avoid "headers already sent" errors
        ob_start();
        //echo "Request: $method $uri\n";
        ob_end_flush();
    }
}

?>
