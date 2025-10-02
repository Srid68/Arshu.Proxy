<?php

class ApiEndpoints {
    private static $internalProxyHost = 'flyarshudata.arshucs.com';

    private static function getInternalWebProxyUrl() {
        return 'https://' . self::$internalProxyHost;
    }

    private static function proxyRequest($method, $uri, $queryString = '') {
        $targetUri = self::getInternalWebProxyUrl() . $uri . $queryString;

        $ch = curl_init();
        curl_setopt($ch, CURLOPT_URL, $targetUri);
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_TIMEOUT, 30); // Reduced timeout
        curl_setopt($ch, CURLOPT_CONNECTTIMEOUT, 10); // Reduced connection timeout
        curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, false);
        curl_setopt($ch, CURLOPT_SSL_VERIFYHOST, false);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/107.0.0.0 Safari/537.36'
        ]);

        // Use the appropriate curl method
        if ($method === 'POST') {
            curl_setopt($ch, CURLOPT_POST, true);
            $postData = file_get_contents('php://input');
            curl_setopt($ch, CURLOPT_POSTFIELDS, $postData);
        } elseif ($method === 'PUT') {
            curl_setopt($ch, CURLOPT_PUT, true);
        } elseif ($method !== 'GET') {
            curl_setopt($ch, CURLOPT_CUSTOMREQUEST, $method);
        }
        // For GET, we don't need to set anything special

        // Get response headers
        $responseHeaders = [];
        curl_setopt($ch, CURLOPT_HEADERFUNCTION, function($ch, $header) use (&$responseHeaders) {
            $len = strlen($header);
            $header = explode(':', $header, 2);
            if (count($header) < 2) return $len;
            $responseHeaders[strtolower(trim($header[0]))] = trim($header[1]);
            return $len;
        });

        $response = curl_exec($ch);
        $httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);
        
        // Check for curl errors
        if ($response === false) {
            $error = curl_error($ch);
            curl_close($ch);
            return ['status' => 502, 'body' => ['error' => 'Proxy Error', 'message' => $error], 'headers' => []];
        }
        
        curl_close($ch);

        return ['status' => $httpCode, 'body' => $response, 'headers' => $responseHeaders];
    }

    public static function mapEndpoints($method, $uri, $queryString = '') {
        // Proxy GET /
        if ($method === 'GET' && $uri === '/') {
            return self::proxyRequest($method, $uri, $queryString);
        }

        // Proxy POST /AppApi/HtmlApi/GetViewComponentHtml
        if ($method === 'POST' && $uri === '/AppApi/HtmlApi/GetViewComponentHtml') {
            return self::proxyRequest($method, $uri, $queryString);
        }

        // Proxy POST /AppApi/HtmlApi/GetPageComponentHtml
        if ($method === 'POST' && $uri === '/AppApi/HtmlApi/GetPageComponentHtml') {
            return self::proxyRequest($method, $uri, $queryString);
        }

        // Proxy GET /Resource/*
        if ($method === 'GET' && strpos($uri, '/Resource/') === 0) {
            return self::proxyRequest($method, $uri, $queryString);
        }

        // Proxy GET /Content/*
        if ($method === 'GET' && strpos($uri, '/Content/') === 0) {
            return self::proxyRequest($method, $uri, $queryString);
        }

        // Catch-all
        return self::proxyRequest($method, $uri, $queryString);
    }
}

?>
