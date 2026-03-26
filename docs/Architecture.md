IoTProject/
├─ docker/
│   └─ docker-compose.yml       ← Kafka、Redis、API 容器化
├─ src/
│   ├─ DeviceSimulator/         ← 模擬裝置資料發送
│   ├─ EventProcessor/          ← 消費 Kafka，計算平均、警報，寫 Redis
│   ├─ IoTAPI/                  ← Minimal API，提供 REST 查詢
│   ├─ IoTDashboard/            ← Vue 3 前端 Dashboard
│   └─ Shared/                  ← 共用 Models (DeviceEvent, DeviceStatus)
└─ docs/