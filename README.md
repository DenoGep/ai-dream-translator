AI Dream Translator

AI-powered web application that interprets user-written dreams using NLP, symbolic reasoning, and cloud-based processing.

Overview

AI Dream Translator is a full-stack web application that allows users to write their dreams and receive AI-generated interpretations.
The system combines Natural Language Processing, symbol extraction, and a symbolic mapping engine to generate meaningful insights based on dream narratives.

Users can:

Write and submit dreams

Receive AI-generated interpretations

View extracted symbols and their meanings

Create accounts, log in, and view past dreams

Use a cloud-hosted backend with OpenAI integration

Features

Dream Interpretation Engine powered by GPT-based models

Symbol Extraction Module (NLP)

User Authentication (Sign Up / Login)

Dream History Dashboard

Cloud Integration (Azure SQL, Azure App Service, etc.)

REST API for dream processing

Secure storage (no secrets committed to source control)

System Architecture:
Frontend (React / HTML / JS)
     ↓ sends dream text
Backend API (ASP.NET Core)
     ↓ processes dream
NLP Pipeline → Symbol Mapper → AI Interpreter (OpenAI API)
     ↓ returns structured result
Azure SQL Database (stores users, dreams, interpretations)

Technologies Used:
Backend

ASP.NET Core Web API

Entity Framework Core

Azure SQL Database

OpenAI API

Frontend

React (or plain HTML/JS depending on your structure)

Axios for API calls

Cloud & DevOps

Azure App Service

Azure SQL

GitHub for version control

Future Improvements:
Symbol frequency analytics

Personalized interpretation profiles

Multi-language dream analysis

Mobile app integration

