Projeto - Cidades ESG Inteligentes (Pontos de Coleta)
Este projeto consiste em uma Web API desenvolvida em .NET 8 voltada para a gestão de pontos de coleta de resíduos, promovendo práticas sustentáveis em cidades inteligentes. A aplicação utiliza Oracle Database e segue os princípios de DevOps para automação e escalabilidade.

🚀 Como executar localmente com Docker
Para rodar o ambiente completo (API + Banco de Dados) sem a necessidade de configurar manualmente o banco de dados:

Certifique-se de que o Docker Desktop está em execução.

No terminal, na raiz do projeto, execute:

Bash
docker-compose up --build
Após a inicialização, a documentação Swagger estará disponível em:
http://localhost:5000/swagger/index.html

⚙️ Pipeline CI/CD
Implementamos um pipeline de integração e entrega contínua utilizando GitHub Actions. O ciclo de vida automatizado inclui:

Build: Compilação da aplicação em ambiente Linux (Ubuntu).

Test: Execução automática dos testes unitários para garantir a integridade do código.

Deploy (Simulado): Estágios de deploy automatizados para ambientes de Staging e Produção.

Nota: O pipeline é disparado automaticamente a cada git push nas branches principais.

🐳 Containerização
A aplicação foi containerizada utilizando uma estratégia de Multi-stage build no Dockerfile, o que reduz o tamanho da imagem final e aumenta a segurança.

Orquestração: Utilizamos o docker-compose.yml para gerenciar dois serviços:

api-esg: Container da aplicação .NET.

db-oracle: Instância do Oracle XE 21-slim.

Estratégias: Uso de redes internas do Docker para comunicação segura entre API e Banco e volumes para persistência de dados.

🛠️ Tecnologias Utilizadas
Stack Principal: .NET 8.0 (C#)

ORM: Entity Framework Core (Oracle Provider)

Banco de Dados: Oracle Database

DevOps/Infra: Docker, Docker Compose e GitHub Actions

Documentação: Swagger (OpenAPI)

📸 Evidências de Funcionamento
1. Swagger e API rodando
<img width="1912" height="1014" alt="swagger" src="https://github.com/user-attachments/assets/8095c15b-805f-4e72-8ad3-a1a71b8de194" />


2. Containers no Docker Desktop
   <img width="1912" height="1013" alt="docker" src="https://github.com/user-attachments/assets/2b404567-f9dd-4133-b8c0-cac8b26d7efa" />


3. Pipeline com Sucesso (GitHub Actions)
![Captura de tela_11-4-2026_1113_github com](https://github.com/user-attachments/assets/27bc74c4-ac1e-4953-b99e-23f65c855a76)
