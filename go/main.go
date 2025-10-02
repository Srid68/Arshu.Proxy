package main

import (
	"net/http"
)

func main() {
	mux := http.NewServeMux()
	setupRoutes(mux)
	handler := apiMiddleware(mux)
	http.ListenAndServe(":8082", handler)
}
