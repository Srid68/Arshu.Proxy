package main

import (
	"encoding/json"
	"net/http"
	"net/http/httputil"
	"net/url"
)

const internalProxyHost = "flyarshudata.arshucs.com"
const internalWebProxyUrl = "https://" + internalProxyHost

func proxyRequest(w http.ResponseWriter, r *http.Request, targetURL string) {
	target, err := url.Parse(targetURL)
	if err != nil {
		http.Error(w, "Invalid target URL", http.StatusInternalServerError)
		return
	}

	proxy := httputil.NewSingleHostReverseProxy(target)

	// Modify the request
	originalDirector := proxy.Director
	proxy.Director = func(req *http.Request) {
		originalDirector(req)
		// Copy headers
		for key, values := range r.Header {
			for _, value := range values {
				req.Header.Add(key, value)
			}
		}
		// Remove hop-by-hop headers
		req.Header.Del("Connection")
		req.Header.Del("Keep-Alive")
		req.Header.Del("Proxy-Authenticate")
		req.Header.Del("Proxy-Authorization")
		req.Header.Del("TE")
		req.Header.Del("Trailers")
		req.Header.Del("Transfer-Encoding")
		req.Header.Del("Upgrade")
	}

	proxy.ServeHTTP(w, r)
}

func helloHandler(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "application/json")
	json.NewEncoder(w).Encode(map[string]string{"message": "Hello World from Go!"})
}

func setupRoutes(mux *http.ServeMux) {
	// Root route
	mux.HandleFunc("/", func(w http.ResponseWriter, r *http.Request) {
		targetURL := internalWebProxyUrl + r.URL.Path + "?" + r.URL.RawQuery
		proxyRequest(w, r, targetURL)
	})

	// POST routes
	mux.HandleFunc("/AppApi/HtmlApi/GetViewComponentHtml", func(w http.ResponseWriter, r *http.Request) {
		if r.Method != http.MethodPost {
			http.Error(w, "Method not allowed", http.StatusMethodNotAllowed)
			return
		}
		targetURL := internalWebProxyUrl + r.URL.Path + "?" + r.URL.RawQuery
		proxyRequest(w, r, targetURL)
	})

	mux.HandleFunc("/AppApi/HtmlApi/GetPageComponentHtml", func(w http.ResponseWriter, r *http.Request) {
		if r.Method != http.MethodPost {
			http.Error(w, "Method not allowed", http.StatusMethodNotAllowed)
			return
		}
		targetURL := internalWebProxyUrl + r.URL.Path + "?" + r.URL.RawQuery
		proxyRequest(w, r, targetURL)
	})

	// Resource routes
	mux.HandleFunc("/Resource/", func(w http.ResponseWriter, r *http.Request) {
		targetURL := internalWebProxyUrl + r.URL.Path + "?" + r.URL.RawQuery
		proxyRequest(w, r, targetURL)
	})

	mux.HandleFunc("/Content/", func(w http.ResponseWriter, r *http.Request) {
		targetURL := internalWebProxyUrl + r.URL.Path + "?" + r.URL.RawQuery
		proxyRequest(w, r, targetURL)
	})

	// Catch-all route
	mux.HandleFunc("/{catch_all}", func(w http.ResponseWriter, r *http.Request) {
		targetURL := internalWebProxyUrl + r.URL.Path + "?" + r.URL.RawQuery
		proxyRequest(w, r, targetURL)
	})
}
