# Initialiser localement si nécessaire
git init
git add .
git commit -m "Initial commit"

# Définir la branche principale (facultatif)
git branch -M main

# Lier au remote GitHub
git remote add origin https://github.com/sirineee22/FederationFootball.git

# Si le dépôt distant est vide
git push -u origin main

# Si le dépôt distant contient déjà des commits, récupérer d'abord puis pousser
# git pull --rebase origin main
# git push -u origin main