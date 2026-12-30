// In development, always fetch from the network and do not enable offline support.
// Activate updates immediately so a prior PWA cache cannot keep serving an old
// index.html with references to framework files from a previous build.
self.addEventListener('install', event => event.waitUntil(self.skipWaiting()));
self.addEventListener('activate', event => event.waitUntil(self.clients.claim()));
self.addEventListener('fetch', () => { });
