import http from 'k6/http';
import { check, sleep } from 'k6';

// Spike test: simulates a sudden surge to 50 VUs to validate store stability (p95 < 500ms, <5% errors).

const BASE_URL = __ENV.BASE_URL || 'http://localhost:8080';

export const options = {
    stages: [
        { duration: '5s', target: 50 },
        { duration: '15s', target: 50 },
        { duration: '5s', target: 0 }
    ],
    thresholds: {
        http_req_duration: ['p(95)<500'],
        http_req_failed: ['rate<0.05']
    }
};

export default function () {
    const resGet = http.get(`${BASE_URL}/api/products?search=amazing`);

    check(resGet, {
        'GET product returns 200': (r) => r.status === 200
    });

    sleep(1);
}