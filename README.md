# hr.makemystamp.com.proxy

A modern reverse proxy built with [.NET 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) and [YARP (Yet Another Reverse Proxy)](https://microsoft.github.io/reverse-proxy/).  
This project is container-ready and supports API documentation via Swagger.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Development](#development)
- [Docker Support](#docker-support)
- [Deployment](#deployment)
- [Troubleshooting](#troubleshooting)
- [References](#references)
- [License](#license)

---

## Overview

This project acts as a gateway, forwarding HTTP requests to backend services using YARP.  
It is ideal for microservices, API gateways, and service mesh scenarios.

---

## Features

- **.NET 8**: Latest LTS runtime.
- **YARP**: Flexible, high-performance reverse proxy.
- **Swagger**: API documentation with Swashbuckle.
- **Docker**: Ready for containerized environments.
- **User Secrets**: Secure local development.

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Docker](https://www.docker.com/) (optional, for containers)
- [Git](https://git-scm.com/)

### Clone the Repository

### Run the Container