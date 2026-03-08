git clone https://github.com/imeanmybabyboy/UrlShortener.git

UrlShortenerFrontend:
- npm i

UrlShortener_v1 (Backend):
View -> Other Windows -> Package Manager Console:
- Add-Migration Initial


About:
- Unauthorized users are able to see the table with Shortened Urls, which were created by other users;
- Unauthorized users can authorize with the Button in the header part
- There are 2 types of users: admin (can create, view, and delete all records) and user (can create, view, and delete records made by that user)

There are 3 pre-made accounts:
- Admin (username: admin, password: admin) - admin
- First user (username: First user, password: user1) - iser
- Second user (username: Second user, password: user2) - user

Base62 used for UrlShortener
