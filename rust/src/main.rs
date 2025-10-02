mod apimiddleware;
mod apiendpoints;

use actix_web::{App, HttpServer};
use apimiddleware::RequestLogging;

#[actix_web::main]
async fn main() -> std::io::Result<()> {
    HttpServer::new(|| {
        App::new()
            .wrap(RequestLogging)
            .configure(apiendpoints::configure_routes)
    })
    .bind(("127.0.0.1", 8081))?
    .run()
    .await
}
