# MPS_DevOps_CINESI
Creación de entorno CI/CD, aplicando metodología DevOps.

# 🎬 CinESI — Plataforma Web de Cine y Entorno DevOps

Aplicación web desarrollada en **C# (.NET 8)** para la gestión de cartelera, selección interactiva de butacas, compra de entradas con descuentos y venta de palomitas/combos, respaldada por un pipeline completo de Integración y Entrega Continua (**CI/CD**).

Proyecto realizado para la asignatura **Metodologías y Procesos Software** (Escuela Superior de Ingeniería — Universidad de Cádiz, Curso 2026/2027)

---

## 🚀 Funcionalidades Principales

* **Cartelera y Sesiones:** Consulta de películas, horarios, duración, clasificación por edad y salas disponibles.
* **Mapa Interactivo de Butacas:** Visualización en tiempo real de asientos libres, seleccionados, vendidos y plazas de movilidad reducida.
* **Cálculo Dinámico de Tarifas:** Aplicación de descuentos (Normal, Estudiante, Senior y Día del Espectador) mediante el patrón **Strategy**.
* **Extras y Combos:** Selección de palomitas y bebidas integrada en el proceso de compra y reflejada en el comprobante final.
* **Emisión de Tickets:** Generación de comprobantes oficiales con código único y persistencia en memoria mediante `CineService`.

---

## 🛠️ Stack Tecnológico y Ecosistema DevOps

| Área | Herramientas | Propósito |
| :--- | :--- | :--- |
| **Lenguaje y Framework** | C#, .NET 8.0 (Blazor) | Desarrollo de la lógica de negocio (POO) y la interfaz web. |
| **Control de Versiones** | Git y GitHub | Repositorio centralizado y disparador automático del flujo CI/CD. |
| **Automatización (Build)** | Gradle `8.10.2` (plugin .NET) | Compilación del proyecto y gestión de tareas de construcción. |
| **Pruebas Automatizadas** | xUnit | Validación de reglas de negocio (aforo, bloqueos TTL, tarifas) como *Quality Gate*. |
| **Orquestación CI/CD** | GoCD `v23.5.0` | Ejecución automática del pipeline (`build`, `test`, `docker`, `deploy`) tras cada `push`. |
| **Contenedorización** | Docker y Docker Compose | Empaquetado y despliegue reproducible del servidor web y agentes de GoCD. |

---

## 📁 Estructura del Repositorio

```text
.
├── src/
│   ├── backend/      # Entidades de dominio, patrones (Factory/Strategy) y CineService
│   ├── frontend/     # Interfaz web en Blazor (.razor y CSS)
│   └── tests/        # Suite de pruebas unitarias automatizadas con xUnit
├── pipeline/         # Configuración de GoCD (docker-compose.yml y Dockerfile.agent)
├── doc/              # Documentación y diagramas UML del proyecto
├── build.gradle      # Script de automatización de compilación y tests
└── Dockerfile        # Definición de imagen para despliegue de la aplicación web

⚙️ Requisitos e Instalación Rápida
Requisitos previos
Linux o Windows 10/11 con WSL2.

Docker y Docker Compose.

.NET 8.0 SDK, Java (JDK) y Gradle 8.10.2.

👥 Equipo de Desarrollo

Juan Neva Vargas — Desarrollo Backend y Lógica de Negocio   
Jaime Marrero Torrejón — Desarrollo Frontend e Interfaz Web   
Ana Isabel Brenes Ramírez — Aseguramiento de la Calidad (QA) y Pruebas xUnit   
Kevin Bauti Huelva — Arquitectura DevOps, Pipeline GoCD y Contenedores Docker