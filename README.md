## 📌 Overview
A real-time event-driven IoT system that simulates device data streaming, processes events using Kafka, and provides instant query via Redis-backed API.

## ▶️ How to Run

1. Start infrastructure
   docker-compose up -d

2. Run services
   - DeviceSimulator
   - EventProcessor
   - IoTAPI

3. Test API
   http://localhost:5170/device/device001

---

## 🏗️ Architecture
IoT Device -> Kafka -> Consumer -> Redis -> API

[DeviceSimulator]
        ↓
      Kafka
        ↓
[EventProcessor]
        ↓
      Redis
        ↓
     IoTAPI

## ⚙️ Tech Stack

- Backend: .NET
- Messaging: Kafka
- Cache: Redis
- API: ASP.NET Core Minimal API
- Container: Docker

## 🚀 Features

- Simulated IoT device data streaming
- Event-driven processing using Kafka Consumer
- Real-time state storage in Redis
- REST API for querying latest device status