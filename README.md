<h1 align="center">
  Exotel Insyts Intelligence 🚀
</h1>

<p align="center">
  <strong>An end-to-end Call Center Intelligence Platform extracting raw audio from Exotel, transcribing with AI, analyzing sentiment with DeepSeek, and visualizing actionable insights on a beautiful Streamlit dashboard.</strong>
</p>

---

## 🌟 Overview

Exotel Insyts Intelligence bridges the gap between raw call recordings and actionable business insights. It automates the extraction of call data, processes the audio using cutting-edge AI models, and provides a sleek dashboard to monitor agent performance, customer sentiment, and call resolutions.

<!-- Insert Hero Image Here -->
*(Provide an image of the dashboard overview here)*

## 🏗️ Architecture & Workflow

The platform consists of a **C# .NET API** for robust data ingestion and a **Python AI pipeline** for analysis and visualization.

1. **Extraction (C# API):** Fetches call records directly from the Exotel platform and stores the raw metadata and recordings safely in AWS S3.
2. **Transcription (AI):** Python scripts pull the `.mp3` files and pass them to **ElevenLabs** (or other highly accurate transcription models) to generate precise text transcripts.
3. **Intelligence (DeepSeek AI):** The transcripts are pushed to **DeepSeek** to extract key metrics:
   - Positive/Negative/Neutral Sentiment
   - Call Categorization (Order, Warranty, Shipment, etc.)
   - Agent Performance Grading
   - Customer Satisfaction & Resolution tracking
4. **Visualization (Streamlit):** The data is aggregated and visualized using a gorgeous, dark-themed Streamlit dashboard. 

---

## 📸 Screenshots

### Analytics Dashboard
<!-- Insert Analytics Image Here -->
*(Provide an image of the Analytics tab showing graphs and KPIs)*

### Call Player & Deep Dive
<!-- Insert Call Player Image Here -->
*(Provide an image of the Audio Player and Transcript view)*

---

## 🚀 Getting Started

### Prerequisites

- **.NET 8 SDK** (for the data extraction API)
- **Python 3.9+** (for the AI and Dashboard)
- **AWS S3** bucket (for storing recordings and intelligence)
- API Keys for **Exotel**, **ElevenLabs**, and **DeepSeek**

### Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/harshgupta-bsc/Exotel-Insyts-Intellegence.git
   cd Exotel-Insyts-Intellegence
   ```

2. **Run the AI Dashboard:**
   ```bash
   cd exotel-audio-player
   pip install -r requirements.txt
   ```

3. **Configure Secrets:**
   Create a `.streamlit/secrets.toml` file inside `exotel-audio-player` with your API keys:
   ```toml
   [exotel]
   api_key = "YOUR_EXOTEL_KEY"

   [deepseek]
   api_key = "YOUR_DEEPSEEK_KEY"

   [aws]
   access_key = "YOUR_AWS_ACCESS_KEY"
   secret_key = "YOUR_AWS_SECRET_KEY"
   bucket_name = "YOUR_BUCKET_NAME"
   ```

4. **Launch the Dashboard:**
   ```bash
   streamlit run dashboard.py
   ```

---

## 🛡️ Security Note

All API keys, environment variables, and local cache directories (`downloads/`, `cache/`) are explicitly ignored in `.gitignore` to prevent accidental leakage of sensitive customer data and credentials.

---
<p align="center">
  <i>Built with ❤️ for advanced call analytics.</i>
</p>
