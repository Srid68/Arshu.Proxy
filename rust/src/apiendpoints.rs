use actix_web::{web, HttpResponse, HttpRequest};
use reqwest::Client;

static INTERNAL_WEB_PROXY_URL: &str = "https://flyarshudata.arshucs.com";

async fn proxy_request(req: HttpRequest, body: Option<web::Bytes>, client: &Client, target_uri: String) -> HttpResponse {
    let mut request_builder = client.request(req.method().clone(), &target_uri);

    // Copy headers, but skip some
    for (key, value) in req.headers() {
        if key != "host" && key != "content-length" && key != "transfer-encoding" {
            request_builder = request_builder.header(key, value);
        }
    }

    if let Some(b) = body {
        if !b.is_empty() {
            request_builder = request_builder.body(b);
        }
    }

    match request_builder.send().await {
        Ok(resp) => {
            let status = resp.status();
            let mut response_builder = HttpResponse::build(status);

            for (key, value) in resp.headers() {
                if key != "transfer-encoding" {
                    response_builder.insert_header((key, value));
                }
            }

            let body_bytes = resp.bytes().await.unwrap_or_default();
            response_builder.body(body_bytes)
        }
        Err(e) => HttpResponse::BadGateway().body(format!("Error proxying request: {}", e)),
    }
}

pub async fn proxy_root_get(req: HttpRequest, client: web::Data<Client>) -> HttpResponse {
    let path = req.path();
    let query_string = req.query_string();
    let target_uri = if query_string.is_empty() {
        format!("{}{}", INTERNAL_WEB_PROXY_URL, path)
    } else {
        format!("{}{}?{}", INTERNAL_WEB_PROXY_URL, path, query_string)
    };
    proxy_request(req, None, &client, target_uri).await
}

pub async fn proxy_root_post(req: HttpRequest, body: web::Bytes, client: web::Data<Client>) -> HttpResponse {
    let path = req.path();
    let query_string = req.query_string();
    let target_uri = if query_string.is_empty() {
        format!("{}{}", INTERNAL_WEB_PROXY_URL, path)
    } else {
        format!("{}{}?{}", INTERNAL_WEB_PROXY_URL, path, query_string)
    };
    proxy_request(req, Some(body), &client, target_uri).await
}

pub async fn proxy_html_get_view(req: HttpRequest, body: web::Bytes, client: web::Data<Client>) -> HttpResponse {
    let path = req.path();
    let query_string = req.query_string();
    let target_uri = if query_string.is_empty() {
        format!("{}{}", INTERNAL_WEB_PROXY_URL, path)
    } else {
        format!("{}{}?{}", INTERNAL_WEB_PROXY_URL, path, query_string)
    };
    proxy_request(req, Some(body), &client, target_uri).await
}

pub async fn proxy_html_get_page(req: HttpRequest, body: web::Bytes, client: web::Data<Client>) -> HttpResponse {
    let path = req.path();
    let query_string = req.query_string();
    let target_uri = if query_string.is_empty() {
        format!("{}{}", INTERNAL_WEB_PROXY_URL, path)
    } else {
        format!("{}{}?{}", INTERNAL_WEB_PROXY_URL, path, query_string)
    };
    proxy_request(req, Some(body), &client, target_uri).await
}

pub async fn proxy_resource(req: HttpRequest, client: web::Data<Client>, path: web::Path<String>) -> HttpResponse {
    let media_path = path.as_ref();
    let query_string = req.query_string();
    let target_uri = if query_string.is_empty() {
        format!("{}/Resource/{}", INTERNAL_WEB_PROXY_URL, media_path)
    } else {
        format!("{}/Resource/{}?{}", INTERNAL_WEB_PROXY_URL, media_path, query_string)
    };
    proxy_request(req, None, &client, target_uri).await
}

pub async fn proxy_content(req: HttpRequest, client: web::Data<Client>, path: web::Path<String>) -> HttpResponse {
    let media_path = path.as_ref();
    let query_string = req.query_string();
    let target_uri = if query_string.is_empty() {
        format!("{}/Content/{}", INTERNAL_WEB_PROXY_URL, media_path)
    } else {
        format!("{}/Content/{}?{}", INTERNAL_WEB_PROXY_URL, media_path, query_string)
    };
    proxy_request(req, None, &client, target_uri).await
}

pub async fn proxy_catch_all(req: HttpRequest, body: Option<web::Bytes>, client: web::Data<Client>) -> HttpResponse {
    let path = req.path();
    let query_string = req.query_string();
    let target_uri = if query_string.is_empty() {
        format!("{}{}", INTERNAL_WEB_PROXY_URL, path)
    } else {
        format!("{}{}?{}", INTERNAL_WEB_PROXY_URL, path, query_string)
    };
    proxy_request(req, body, &client, target_uri).await
}

pub fn configure_routes(cfg: &mut web::ServiceConfig) {
    let client = Client::new();
    cfg.app_data(web::Data::new(client));
    cfg.route("/", web::get().to(proxy_root_get));
    cfg.route("/", web::post().to(proxy_root_post));
    cfg.route("/AppApi/HtmlApi/GetViewComponentHtml", web::post().to(proxy_html_get_view));
    cfg.route("/AppApi/HtmlApi/GetPageComponentHtml", web::post().to(proxy_html_get_page));
    cfg.route("/Resource/{media_path:.*}", web::get().to(proxy_resource));
    cfg.route("/Content/{media_path:.*}", web::get().to(proxy_content));
    cfg.route("/{catch_all:.*}", web::route().to(proxy_catch_all));
}
