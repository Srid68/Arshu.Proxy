# Use Ubuntu as base image (compatible with both Docker and Podman)
FROM ubuntu:24.04

# Avoid prompts from apt
ENV DEBIAN_FRONTEND=noninteractive

# Install system dependencies
RUN apt-get update && apt-get install -y \
    wget \
    curl \
    git \
    sudo \
    ca-certificates \
    build-essential \
    pkg-config \
    libzstd-dev \
    libssl-dev \
    lldb \
    && rm -rf /var/lib/apt/lists/*

# Create vscode user
RUN useradd -m -s /bin/bash vscode \
    && echo 'vscode ALL=(ALL) NOPASSWD:ALL' >> /etc/sudoers

# Install .NET SDK (as root) - use stable 9.0 via install script
RUN wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh \
    && chmod +x dotnet-install.sh \
    && ./dotnet-install.sh --channel 9.0 --install-dir /usr/share/dotnet \
    && rm dotnet-install.sh \
    && ln -s /usr/share/dotnet/dotnet /usr/bin/dotnet

# Install Node.js (as root)
RUN curl -fsSL https://deb.nodesource.com/setup_18.x | bash - \
    && apt-get install -y nodejs \
    && rm -rf /var/lib/apt/lists/*

# Install PHP (as root)
RUN apt-get update && apt-get install -y php php-cli php-curl \
    && rm -rf /var/lib/apt/lists/*

# Install Composer (as root)
RUN curl -sS https://getcomposer.org/installer | php -- --install-dir=/usr/local/bin --filename=composer

# Install Go (as root) - use stable version
RUN wget -O go.tar.gz "https://golang.org/dl/go1.22.0.linux-amd64.tar.gz" \
    && tar -C /usr/local -xzf go.tar.gz \
    && rm go.tar.gz \
    && echo 'export PATH=$PATH:/usr/local/go/bin' >> /etc/bash.bashrc

# Create workspace directory
RUN mkdir -p /workspaces && chown -R vscode:vscode /workspaces

# Switch to vscode user
USER vscode
WORKDIR /home/vscode

# Install Rust (as vscode user)
RUN curl --proto '=https' --tlsv1.2 -sSf https://sh.rustup.rs | sh -s -- -y \
    && . ~/.cargo/env \
    && rustup component add rust-analyzer

# Install Go tools (gopls and Delve)
RUN /usr/local/go/bin/go install golang.org/x/tools/gopls@latest
RUN /usr/local/go/bin/go install github.com/go-delve/delve/cmd/dlv@latest
RUN /usr/local/go/bin/go install honnef.co/go/tools/cmd/staticcheck@latest

# Set environment variables for vscode user
ENV PATH="$PATH:/usr/local/go/bin:/usr/share/dotnet:/home/vscode/.cargo/bin:/home/vscode/go/bin:/usr/local/bin"
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
ENV GOPATH=/home/vscode/go
ENV GOROOT=/usr/local/go
ENV ZSTD_SYS_USE_PKG_CONFIG=1

# Ensure the workspace directory exists and has correct permissions
RUN mkdir -p /workspaces && chown -R vscode:vscode /workspaces

# Switch back to root for final setup
USER root

# Switch back to vscode user
USER vscode
