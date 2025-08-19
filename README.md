# Playwright C# Automation Framework

This project demonstrates UI automation using Playwright with C#.

## 🚀 Features

- UI automation using Playwright (.NET)
- Basic test execution using NUnit
- Structured test setup

## 🛠️ Tech Stack

- Playwright (.NET)
- C#
- NUnit

## 📁 Project Structure

- tests/ → test cases
- project file → configuration

## ⚙️ Setup

1. Copy `.env.example` to `.env` (it is git-ignored, so your values stay on your machine).
2. Fill in `APP_LOGIN_URL`, `APP_USERNAME`, `APP_PASSWORD`, `APP_OFFICE_ID` and `APP_OFFICE_LABEL` for the app you test.
3. Run `dotnet build`, install the browsers with `pwsh bin/Debug/net8.0/playwright.ps1 install`, then `dotnet test`.

Tests are marked Inconclusive when a setting is missing. Traces and videos are written to `trace/` and `videos/`, which are also git-ignored.

## 🎯 Purpose

This project showcases my experience with Playwright using C# for UI automation.
