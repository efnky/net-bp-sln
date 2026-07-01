# net-bp-sln 🔴 — Bölüm 5 (buildpack)

.sln çoklu proje: src/Web (Sdk.Web) + src/Core (classlib), Web→Core ref. **Dockerfile YOK**, buildpack ile deploy.
Beklenen 🔴: Paketo dotnet-publish/execute hangi projeyi entry alacak? `BP_DOTNET_PROJECT_PATH` belirsizliği → yanlış proje / runtimeconfig karışıklığı. Doğrula.
