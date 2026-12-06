# Modulo: UNIVERSITY SIS

Totale endpoint: **79**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `DELETE` | `/api/v1/university/bookings/{id}` | `university.bookings.cancel` | `Modules\UniversitySis\Http\Controllers\ExamController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/bookings/{id}/decision` | `university.bookings.decision` | `Modules\UniversitySis\Http\Controllers\ExamController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/careers` | `university.careers.index` | `Modules\UniversitySis\Http\Controllers\CareerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/careers` | `university.careers.store` | `Modules\UniversitySis\Http\Controllers\CareerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/careers/rank-admissions` | `university.careers.rank-admissions` | `Modules\UniversitySis\Http\Controllers\CareerController@rankAdmissions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `PUT` | `/api/v1/university/careers/{id}` | `university.careers.update` | `Modules\UniversitySis\Http\Controllers\CareerController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/careers/{id}` | `university.careers.show` | `Modules\UniversitySis\Http\Controllers\CareerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/anvur-surveys` | `university.careers.anvur-surveys` | `Modules\UniversitySis\Http\Controllers\ExamController@survey` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/bookings` | `university.careers.bookings` | `Modules\UniversitySis\Http\Controllers\ExamController@careerBookings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/catalog` | `university.careers.catalog` | `Modules\UniversitySis\Http\Controllers\CareerController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/events` | `university.careers.events` | `Modules\UniversitySis\Http\Controllers\CareerController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/exam-board` | `university.careers.exam-board` | `Modules\UniversitySis\Http\Controllers\ExamController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/graduation` | `university.careers.graduation` | `Modules\UniversitySis\Http\Controllers\GraduationController@forCareer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/matriculate` | `university.careers.matriculate` | `Modules\UniversitySis\Http\Controllers\CareerController@matriculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/mobility` | `university.careers.mobility` | `Modules\UniversitySis\Http\Controllers\MobilityController@forCareer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/mobility` | `university.careers.mobility.store` | `Modules\UniversitySis\Http\Controllers\MobilityController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/renew` | `university.careers.renew` | `Modules\UniversitySis\Http\Controllers\CareerController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/careers/{id}/simulate-gpa` | `university.careers.simulate-gpa` | `Modules\UniversitySis\Http\Controllers\CareerController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/status` | `university.careers.status` | `Modules\UniversitySis\Http\Controllers\CareerController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/study-plans` | `university.careers.study-plans` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@forCareer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/study-plans` | `university.study-plans.store` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/study-plans/preview` | `university.study-plans.preview` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/switch-program` | `university.careers.switch-program` | `Modules\UniversitySis\Http\Controllers\CareerController@switchProgram` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/careers/{id}/thesis` | `university.careers.thesis.store` | `Modules\UniversitySis\Http\Controllers\GraduationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/transcript` | `university.careers.transcript` | `Modules\UniversitySis\Http\Controllers\CareerController@transcript` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/transfer-in` | `university.careers.transfer-in` | `Modules\UniversitySis\Http\Controllers\CareerController@transferIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/careers/{id}/transfer-out` | `university.careers.transfer-out` | `Modules\UniversitySis\Http\Controllers\CareerController@transferOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/careers/{id}/tuition` | `university.careers.tuition` | `Modules\UniversitySis\Http\Controllers\TuitionController@forCareer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/careers/{id}/tuition/assess` | `university.tuition.assess` | `Modules\UniversitySis\Http\Controllers\TuitionController@assess` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/courses` | `university.courses.index` | `Modules\UniversitySis\Http\Controllers\ProgramController@courses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/courses` | `university.courses.store` | `Modules\UniversitySis\Http\Controllers\ProgramController@storeCourse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `PUT` | `/api/v1/university/courses/{id}` | `university.courses.update` | `Modules\UniversitySis\Http\Controllers\ProgramController@updateCourse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `DELETE` | `/api/v1/university/courses/{id}` | `university.courses.destroy` | `Modules\UniversitySis\Http\Controllers\ProgramController@destroyCourse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/dashboard` | `university.dashboard` | `Modules\UniversitySis\Http\Controllers\CareerController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/exam-sessions` | `university.exam-sessions.index` | `Modules\UniversitySis\Http\Controllers\ExamController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/exam-sessions` | `university.exam-sessions.store` | `Modules\UniversitySis\Http\Controllers\ExamController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `PUT` | `/api/v1/university/exam-sessions/{id}` | `university.exam-sessions.update` | `Modules\UniversitySis\Http\Controllers\ExamController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `DELETE` | `/api/v1/university/exam-sessions/{id}` | `university.exam-sessions.destroy` | `Modules\UniversitySis\Http\Controllers\ExamController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/exam-sessions/{id}/apply-silent-consent` | `university.exam-sessions.silent-consent` | `Modules\UniversitySis\Http\Controllers\ExamController@silentConsent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/exam-sessions/{id}/bookings` | `university.exam-sessions.bookings` | `Modules\UniversitySis\Http\Controllers\ExamController@bookings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/exam-sessions/{id}/bookings` | `university.exam-sessions.book` | `Modules\UniversitySis\Http\Controllers\ExamController@book` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/exam-sessions/{id}/close-booking` | `university.exam-sessions.close-booking` | `Modules\UniversitySis\Http\Controllers\ExamController@closeBooking` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/exam-sessions/{id}/close-minutes` | `university.exam-sessions.close-minutes` | `Modules\UniversitySis\Http\Controllers\ExamController@closeMinutes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/exam-sessions/{id}/eligibility` | `university.exam-sessions.eligibility` | `Modules\UniversitySis\Http\Controllers\ExamController@eligibility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `PUT` | `/api/v1/university/exam-sessions/{id}/grades` | `university.exam-sessions.grades` | `Modules\UniversitySis\Http\Controllers\ExamController@grades` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/exam-sessions/{id}/publish-grades` | `university.exam-sessions.publish` | `Modules\UniversitySis\Http\Controllers\ExamController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/exam-sessions/{id}/verify-seal` | `university.exam-sessions.verify-seal` | `Modules\UniversitySis\Http\Controllers\ExamController@verifySeal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/exports/{kind}` | `university.exports` | `Modules\UniversitySis\Http\Controllers\TuitionController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/me` | `university.me` | `Modules\UniversitySis\Http\Controllers\CareerController@me` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/mobility` | `university.mobility.index` | `Modules\UniversitySis\Http\Controllers\MobilityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/mobility/{id}/approve` | `university.mobility.approve` | `Modules\UniversitySis\Http\Controllers\MobilityController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/mobility/{id}/recognize` | `university.mobility.recognize` | `Modules\UniversitySis\Http\Controllers\MobilityController@recognize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/mobility/{id}/reject` | `university.mobility.reject` | `Modules\UniversitySis\Http\Controllers\MobilityController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/mobility/{id}/submit` | `university.mobility.submit` | `Modules\UniversitySis\Http\Controllers\MobilityController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/mobility/{id}/tor` | `university.mobility.tor` | `Modules\UniversitySis\Http\Controllers\MobilityController@tor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/prerequisites` | `university.prerequisites.store` | `Modules\UniversitySis\Http\Controllers\ProgramController@storePrerequisite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `DELETE` | `/api/v1/university/prerequisites/{id}` | `university.prerequisites.destroy` | `Modules\UniversitySis\Http\Controllers\ProgramController@destroyPrerequisite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/programs` | `university.programs.index` | `Modules\UniversitySis\Http\Controllers\ProgramController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/programs` | `university.programs.store` | `Modules\UniversitySis\Http\Controllers\ProgramController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/programs/{id}` | `university.programs.show` | `Modules\UniversitySis\Http\Controllers\ProgramController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `PUT` | `/api/v1/university/programs/{id}` | `university.programs.update` | `Modules\UniversitySis\Http\Controllers\ProgramController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `DELETE` | `/api/v1/university/programs/{id}` | `university.programs.destroy` | `Modules\UniversitySis\Http\Controllers\ProgramController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/programs/{id}/catalog` | `university.programs.catalog` | `Modules\UniversitySis\Http\Controllers\ProgramController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/study-plans` | `university.study-plans.index` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `PUT` | `/api/v1/university/study-plans/{id}` | `university.study-plans.update` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/study-plans/{id}/approve` | `university.study-plans.approve` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/study-plans/{id}/reject` | `university.study-plans.reject` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/study-plans/{id}/submit` | `university.study-plans.submit` | `Modules\UniversitySis\Http\Controllers\StudyPlanController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/thesis` | `university.thesis.index` | `Modules\UniversitySis\Http\Controllers\GraduationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/thesis/{id}/approve-supervisor` | `university.thesis.approve` | `Modules\UniversitySis\Http\Controllers\GraduationController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/thesis/{id}/deposit` | `university.thesis.deposit` | `Modules\UniversitySis\Http\Controllers\GraduationController@deposit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `GET|HEAD` | `/api/v1/university/thesis/{id}/diploma-supplement` | `university.thesis.diploma-supplement` | `Modules\UniversitySis\Http\Controllers\GraduationController@supplement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/thesis/{id}/graduate` | `university.thesis.graduate` | `Modules\UniversitySis\Http\Controllers\GraduationController@graduate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/thesis/{id}/open-badge` | `university.thesis.open-badge` | `Modules\UniversitySis\Http\Controllers\GraduationController@openBadge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student` |
| `POST` | `/api/v1/university/thesis/{id}/plagiarism` | `university.thesis.plagiarism` | `Modules\UniversitySis\Http\Controllers\GraduationController@plagiarism` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/thesis/{id}/schedule` | `university.thesis.schedule` | `Modules\UniversitySis\Http\Controllers\GraduationController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `GET|HEAD` | `/api/v1/university/tuition` | `university.tuition.index` | `Modules\UniversitySis\Http\Controllers\TuitionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/tuition/sweep-overdue` | `university.tuition.sweep-overdue` | `Modules\UniversitySis\Http\Controllers\TuitionController@sweepOverdue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |
| `POST` | `/api/v1/university/tuition/{id}/mark-paid` | `university.tuition.mark-paid` | `Modules\UniversitySis\Http\Controllers\TuitionController@markPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `DELETE /api/v1/university/bookings/{id}`

- **Route Name**: `university.bookings.cancel`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamBookingResource`
  - `id`: `$this->id`
  - `exam_session_id`: `$this->exam_session_id`
  - `student_career_id`: `$this->student_career_id`
  - `anvur_survey_completed`: `$this->anvur_survey_completed`
  - `booking_status`: `$this->booking_status->value`
  - `raw_grade`: `$this->raw_grade === null ? null : (float) $this->raw_grade`
  - `grade_label`: `$this->grade_label`
  - `cum_laude`: `$this->cum_laude`
  - `is_passed`: `$this->is_passed`
  - `student_decision`: `$this->student_decision->value`
  - `decision_deadline_at`: `$this->decision_deadline_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `student`: `$this->whenLoaded('career', fn(): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name])`
  - `session`: `$this->whenLoaded('session', fn(): ExamSessionResource => new ExamSessionResource($this->session))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\ExamSessionResource`**:
    - `id`: `$this->id`
    - `course_module_id`: `$this->course_module_id`
    - `academic_year`: `$this->academic_year`
    - `session_name`: `$this->session_name`
    - `exam_date`: `$this->exam_date->toIso8601String()`
    - `room`: `$this->room`
    - `commission_president_id`: `$this->commission_president_id`
    - `commission_members_json`: `$this->commission_members_json`
    - `status`: `$this->status->value`
    - `decision_window_days`: `$this->decision_window_days`
    - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
    - `feq_signature_hash`: `$this->feq_signature_hash`
    - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
    - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
    - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/bookings/{id}/decision`

- **Route Name**: `university.bookings.decision`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\DecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `decision`: `['required', 'in:accepted,rejected']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamBookingResource`
  - `id`: `$this->id`
  - `exam_session_id`: `$this->exam_session_id`
  - `student_career_id`: `$this->student_career_id`
  - `anvur_survey_completed`: `$this->anvur_survey_completed`
  - `booking_status`: `$this->booking_status->value`
  - `raw_grade`: `$this->raw_grade === null ? null : (float) $this->raw_grade`
  - `grade_label`: `$this->grade_label`
  - `cum_laude`: `$this->cum_laude`
  - `is_passed`: `$this->is_passed`
  - `student_decision`: `$this->student_decision->value`
  - `decision_deadline_at`: `$this->decision_deadline_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `student`: `$this->whenLoaded('career', fn(): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name])`
  - `session`: `$this->whenLoaded('session', fn(): ExamSessionResource => new ExamSessionResource($this->session))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\ExamSessionResource`**:
    - `id`: `$this->id`
    - `course_module_id`: `$this->course_module_id`
    - `academic_year`: `$this->academic_year`
    - `session_name`: `$this->session_name`
    - `exam_date`: `$this->exam_date->toIso8601String()`
    - `room`: `$this->room`
    - `commission_president_id`: `$this->commission_president_id`
    - `commission_members_json`: `$this->commission_members_json`
    - `status`: `$this->status->value`
    - `decision_window_days`: `$this->decision_window_days`
    - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
    - `feq_signature_hash`: `$this->feq_signature_hash`
    - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
    - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
    - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers`

- **Route Name**: `university.careers.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers`

- **Route Name**: `university.careers.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveCareerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `first_name`: `[$required, 'string', 'max:100']`
    - `last_name`: `[$required, 'string', 'max:100']`
    - `birth_date`: `['nullable', 'date_format:Y-m-d', 'before:today']`
    - `fiscal_code`: `['nullable', 'string', 'max:20']`
    - `email`: `['nullable', 'email', 'max:190']`
    - `degree_program_id`: `[$required, 'uuid']`
    - `cohort_year`: `[$required, 'integer', 'between:1990,2100']`
    - `admission_score`: `['nullable', 'numeric', 'between:0,1000']`
    - `tax_domicile_country`: `['sometimes', 'string', 'size:2']`
    - `swiss_canton_of_origin`: `['nullable', 'string', 'size:2']`
    - `isee_u_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `isee_u_protocol_inps`: `['nullable', 'string', 'max:40']`
    - `sius_federal_id_ch`: `['nullable', 'string', 'max:30']`
    - `contact_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/rank-admissions`

- **Route Name**: `university.careers.rank-admissions`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@rankAdmissions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\RankAdmissionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `degree_program_id`: `['required', 'uuid']`
    - `cohort_year`: `['required', 'integer', 'between:1990,2100']`
    - `seats`: `['required', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/university/careers/{id}`

- **Route Name**: `university.careers.update`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveCareerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `first_name`: `[$required, 'string', 'max:100']`
    - `last_name`: `[$required, 'string', 'max:100']`
    - `birth_date`: `['nullable', 'date_format:Y-m-d', 'before:today']`
    - `fiscal_code`: `['nullable', 'string', 'max:20']`
    - `email`: `['nullable', 'email', 'max:190']`
    - `degree_program_id`: `[$required, 'uuid']`
    - `cohort_year`: `[$required, 'integer', 'between:1990,2100']`
    - `admission_score`: `['nullable', 'numeric', 'between:0,1000']`
    - `tax_domicile_country`: `['sometimes', 'string', 'size:2']`
    - `swiss_canton_of_origin`: `['nullable', 'string', 'size:2']`
    - `isee_u_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `isee_u_protocol_inps`: `['nullable', 'string', 'max:40']`
    - `sius_federal_id_ch`: `['nullable', 'string', 'max:30']`
    - `contact_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}`

- **Route Name**: `university.careers.show`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ProgramResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `level`: `$this->level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `ministerial_class`: `$this->ministerial_class`
  - `sius_federal_code`: `$this->sius_federal_code`
  - `academic_year_cohort`: `$this->academic_year_cohort`
  - `required_credits_cfu_ects`: `$this->required_credits_cfu_ects`
  - `standard_duration_years`: `$this->standard_duration_years`
  - `degree_scale`: `$this->degree_scale->value`
  - `graduation_formula`: `$this->graduation_formula`
  - `credit_rules`: `$this->credit_rules`
  - `tuition_config`: `$this->tuition_config`
  - `field_group`: `$this->field_group`
  - `host_canton`: `$this->host_canton`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_iban`: `$this->creditor_iban`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/anvur-surveys`

- **Route Name**: `university.careers.anvur-surveys`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@survey`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\CompleteSurveyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `course_module_id`: `['required', 'uuid']`
    - `academic_year`: `['required', 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `answers`: `['required', 'array', 'min:1', 'max:40']`
    - `answers.*`: `['nullable', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(['id' => $survey->id, 'course_module_id' => $survey->course_module_id, 'academic_year' => $survey->academic_year, 'completed_at' => $survey->completed_at->toIso8601String()], $this->message('survey_completed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/bookings`

- **Route Name**: `university.careers.bookings`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@careerBookings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamBookingResource`
  - `id`: `$this->id`
  - `exam_session_id`: `$this->exam_session_id`
  - `student_career_id`: `$this->student_career_id`
  - `anvur_survey_completed`: `$this->anvur_survey_completed`
  - `booking_status`: `$this->booking_status->value`
  - `raw_grade`: `$this->raw_grade === null ? null : (float) $this->raw_grade`
  - `grade_label`: `$this->grade_label`
  - `cum_laude`: `$this->cum_laude`
  - `is_passed`: `$this->is_passed`
  - `student_decision`: `$this->student_decision->value`
  - `decision_deadline_at`: `$this->decision_deadline_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `student`: `$this->whenLoaded('career', fn(): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name])`
  - `session`: `$this->whenLoaded('session', fn(): ExamSessionResource => new ExamSessionResource($this->session))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\ExamSessionResource`**:
    - `id`: `$this->id`
    - `course_module_id`: `$this->course_module_id`
    - `academic_year`: `$this->academic_year`
    - `session_name`: `$this->session_name`
    - `exam_date`: `$this->exam_date->toIso8601String()`
    - `room`: `$this->room`
    - `commission_president_id`: `$this->commission_president_id`
    - `commission_members_json`: `$this->commission_members_json`
    - `status`: `$this->status->value`
    - `decision_window_days`: `$this->decision_window_days`
    - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
    - `feq_signature_hash`: `$this->feq_signature_hash`
    - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
    - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
    - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/catalog`

- **Route Name**: `university.careers.catalog`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `ssd`: `$this->ssd`
  - `cfu_ects`: `$this->cfu_ects`
  - `workload_hours`: `$this->workload_hours`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `taf_or_category`: `$this->taf_or_category->value`
  - `is_mandatory`: `$this->is_mandatory`
  - `teacher_id`: `$this->teacher_id`
  - `teacher_name`: `$this->teacher_name`
  - `is_active`: `$this->is_active`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\PrerequisiteResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `course_module_id`: `$this->course_module_id`
  - `prerequisite_course_module_id`: `$this->prerequisite_course_module_id`
  - `rule_type`: `$this->rule_type->value`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ProgramResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `level`: `$this->level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `ministerial_class`: `$this->ministerial_class`
  - `sius_federal_code`: `$this->sius_federal_code`
  - `academic_year_cohort`: `$this->academic_year_cohort`
  - `required_credits_cfu_ects`: `$this->required_credits_cfu_ects`
  - `standard_duration_years`: `$this->standard_duration_years`
  - `degree_scale`: `$this->degree_scale->value`
  - `graduation_formula`: `$this->graduation_formula`
  - `credit_rules`: `$this->credit_rules`
  - `tuition_config`: `$this->tuition_config`
  - `field_group`: `$this->field_group`
  - `host_canton`: `$this->host_canton`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_iban`: `$this->creditor_iban`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/events`

- **Route Name**: `university.careers.events`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerEventResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `event_type`: `$this->event_type->value`
  - `event_date`: `$this->event_date->toDateString()`
  - `from_status`: `$this->from_status`
  - `to_status`: `$this->to_status`
  - `validated_credits`: `$this->validated_credits`
  - `counterpart_institution`: `$this->counterpart_institution`
  - `payload`: `$this->payload`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/exam-board`

- **Route Name**: `university.careers.exam-board`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamSessionResource`
  - `id`: `$this->id`
  - `course_module_id`: `$this->course_module_id`
  - `academic_year`: `$this->academic_year`
  - `session_name`: `$this->session_name`
  - `exam_date`: `$this->exam_date->toIso8601String()`
  - `room`: `$this->room`
  - `commission_president_id`: `$this->commission_president_id`
  - `commission_members_json`: `$this->commission_members_json`
  - `status`: `$this->status->value`
  - `decision_window_days`: `$this->decision_window_days`
  - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
  - `feq_signature_hash`: `$this->feq_signature_hash`
  - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
  - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
  - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\CourseResource`**:
    - `id`: `$this->id`
    - `degree_program_id`: `$this->degree_program_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `ssd`: `$this->ssd`
    - `cfu_ects`: `$this->cfu_ects`
    - `workload_hours`: `$this->workload_hours`
    - `academic_year`: `$this->academic_year`
    - `semester`: `$this->semester`
    - `taf_or_category`: `$this->taf_or_category->value`
    - `is_mandatory`: `$this->is_mandatory`
    - `teacher_id`: `$this->teacher_id`
    - `teacher_name`: `$this->teacher_name`
    - `is_active`: `$this->is_active`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamBookingResource`
  - `id`: `$this->id`
  - `exam_session_id`: `$this->exam_session_id`
  - `student_career_id`: `$this->student_career_id`
  - `anvur_survey_completed`: `$this->anvur_survey_completed`
  - `booking_status`: `$this->booking_status->value`
  - `raw_grade`: `$this->raw_grade === null ? null : (float) $this->raw_grade`
  - `grade_label`: `$this->grade_label`
  - `cum_laude`: `$this->cum_laude`
  - `is_passed`: `$this->is_passed`
  - `student_decision`: `$this->student_decision->value`
  - `decision_deadline_at`: `$this->decision_deadline_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `student`: `$this->whenLoaded('career', fn(): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name])`
  - `session`: `$this->whenLoaded('session', fn(): ExamSessionResource => new ExamSessionResource($this->session))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\ExamSessionResource`**:
    - `id`: `$this->id`
    - `course_module_id`: `$this->course_module_id`
    - `academic_year`: `$this->academic_year`
    - `session_name`: `$this->session_name`
    - `exam_date`: `$this->exam_date->toIso8601String()`
    - `room`: `$this->room`
    - `commission_president_id`: `$this->commission_president_id`
    - `commission_members_json`: `$this->commission_members_json`
    - `status`: `$this->status->value`
    - `decision_window_days`: `$this->decision_window_days`
    - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
    - `feq_signature_hash`: `$this->feq_signature_hash`
    - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
    - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
    - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/graduation`

- **Route Name**: `university.careers.graduation`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@forCareer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ThesisResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `thesis_title`: `$this->thesis_title`
  - `supervisor_teacher_id`: `$this->supervisor_teacher_id`
  - `co_supervisor_name`: `$this->co_supervisor_name`
  - `status`: `$this->status->value`
  - `plagiarism_similarity_score`: `$this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score`
  - `plagiarism_checked_at`: `$this->plagiarism_checked_at?->toIso8601String()`
  - `pdfa_sha256`: `$this->pdfa_sha256`
  - `has_pdfa`: `$this->pdfa_file_path !== null`
  - `supervisor_approved_at`: `$this->supervisor_approved_at?->toIso8601String()`
  - `graduation_session_date`: `$this->graduation_session_date?->toDateString()`
  - `starting_weighted_base_110`: `$this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110`
  - `commission_bonus_points`: `$this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points`
  - `commission_laude`: `$this->commission_laude`
  - `final_grade_display`: `$this->final_grade_display`
  - `final_grade_numeric`: `$this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric`
  - `virtual_stamp_duty_auth`: `$this->virtual_stamp_duty_auth`
  - `minutes_closed_at`: `$this->minutes_closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/matriculate`

- **Route Name**: `university.careers.matriculate`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@matriculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/mobility`

- **Route Name**: `university.careers.mobility`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@forCareer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\MobilityResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `programme`: `$this->programme->value`
  - `host_institution_name`: `$this->host_institution_name`
  - `host_country`: `$this->host_country`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `status`: `$this->status->value`
  - `ola_learning_agreement_json`: `$this->ola_learning_agreement_json`
  - `tor_transcript_json`: `$this->tor_transcript_json`
  - `ects_grade_conversion_table_json`: `$this->ects_grade_conversion_table_json`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/mobility`

- **Route Name**: `university.careers.mobility.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\ProposeMobilityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `programme`: `['required', Rule::enum(MobilityProgramme::class)]`
    - `host_institution_name`: `['required', 'string', 'max:190']`
    - `host_country`: `['required', 'string', 'size:2']`
    - `academic_year`: `['required', 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `semester`: `['sometimes', 'integer', 'between:1,2']`
    - `ola`: `['required', 'array']`
    - `ola.start_date`: `['nullable', 'date']`
    - `ola.end_date`: `['nullable', 'date', 'after_or_equal:ola.start_date']`
    - `ola.host_courses`: `['required', 'array', 'min:1', 'max:40']`
    - `ola.host_courses.*.code`: `['required', 'string', 'max:40']`
    - `ola.host_courses.*.name`: `['required', 'string', 'max:190']`
    - `ola.host_courses.*.ects`: `['required', 'numeric', 'between:0.5,60']`
    - `ola.mappings`: `['required', 'array', 'min:1', 'max:40']`
    - `ola.mappings.*.host_code`: `['required', 'string', 'max:40']`
    - `ola.mappings.*.home_course_id`: `['required', 'uuid']`
    - `ects_grade_conversion_table`: `['nullable', 'array']`
    - `ects_grade_conversion_table.*`: `['numeric', 'between:0,30']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\MobilityResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `programme`: `$this->programme->value`
  - `host_institution_name`: `$this->host_institution_name`
  - `host_country`: `$this->host_country`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `status`: `$this->status->value`
  - `ola_learning_agreement_json`: `$this->ola_learning_agreement_json`
  - `tor_transcript_json`: `$this->tor_transcript_json`
  - `ects_grade_conversion_table_json`: `$this->ects_grade_conversion_table_json`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/renew`

- **Route Name**: `university.careers.renew`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\RenewCareerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `academic_year`: `['required', 'string', 'regex:/^\d{4}\/\d{4}$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/simulate-gpa`

- **Route Name**: `university.careers.simulate-gpa`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SimulateGpaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `exams`: `['present', 'array', 'max:40']`
    - `exams.*.cfu_ects`: `['required', 'integer', 'between:1,60']`
    - `exams.*.expected_grade`: `['required', 'numeric', 'between:0,30']`
    - `exams.*.cum_laude`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($simulator->simulate($id, (array) $request->validated('exams')), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/status`

- **Route Name**: `university.careers.status`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\ChangeStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(EnrollmentStatus::class)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/study-plans`

- **Route Name**: `university.careers.study-plans`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@forCareer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\StudyPlanResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `academic_year`: `$this->academic_year`
  - `status`: `$this->status->value`
  - `curriculum`: `$this->curriculum`
  - `selected_course_ids`: `$this->selected_course_ids`
  - `total_credits`: `$this->total_credits`
  - `validation_diagnostics`: `$this->validation_diagnostics`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/study-plans`

- **Route Name**: `university.study-plans.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveStudyPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `academic_year`: `[$required, 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `curriculum`: `['nullable', 'string', 'max:120']`
    - `course_ids`: `['required', 'array', 'max:200']`
    - `course_ids.*`: `['uuid']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\StudyPlanResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `academic_year`: `$this->academic_year`
  - `status`: `$this->status->value`
  - `curriculum`: `$this->curriculum`
  - `selected_course_ids`: `$this->selected_course_ids`
  - `total_credits`: `$this->total_credits`
  - `validation_diagnostics`: `$this->validation_diagnostics`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/study-plans/preview`

- **Route Name**: `university.study-plans.preview`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\PreviewStudyPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `course_ids`: `['present', 'array', 'max:200']`
    - `course_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->preview($id, array_map('strval', (array) $request->validated('course_ids'))), $this->message('plan_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/switch-program`

- **Route Name**: `university.careers.switch-program`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@switchProgram`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SwitchProgramRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `degree_program_id`: `['required', 'uuid']`
    - `recognitions`: `['sometimes', 'array', 'max:200']`
    - `recognitions.*.from_course_id`: `['required', 'uuid']`
    - `recognitions.*.to_course_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/thesis`

- **Route Name**: `university.careers.thesis.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\RequestThesisRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `thesis_title`: `['required', 'string', 'max:255']`
    - `supervisor_teacher_id`: `['nullable', 'uuid']`
    - `co_supervisor_name`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ThesisResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `thesis_title`: `$this->thesis_title`
  - `supervisor_teacher_id`: `$this->supervisor_teacher_id`
  - `co_supervisor_name`: `$this->co_supervisor_name`
  - `status`: `$this->status->value`
  - `plagiarism_similarity_score`: `$this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score`
  - `plagiarism_checked_at`: `$this->plagiarism_checked_at?->toIso8601String()`
  - `pdfa_sha256`: `$this->pdfa_sha256`
  - `has_pdfa`: `$this->pdfa_file_path !== null`
  - `supervisor_approved_at`: `$this->supervisor_approved_at?->toIso8601String()`
  - `graduation_session_date`: `$this->graduation_session_date?->toDateString()`
  - `starting_weighted_base_110`: `$this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110`
  - `commission_bonus_points`: `$this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points`
  - `commission_laude`: `$this->commission_laude`
  - `final_grade_display`: `$this->final_grade_display`
  - `final_grade_numeric`: `$this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric`
  - `virtual_stamp_duty_auth`: `$this->virtual_stamp_duty_auth`
  - `minutes_closed_at`: `$this->minutes_closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/transcript`

- **Route Name**: `university.careers.transcript`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@transcript`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\TranscriptRecordResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `course_module_id`: `$this->course_module_id`
  - `exam_session_id`: `$this->exam_session_id`
  - `credits_cfu_ects`: `$this->credits_cfu_ects`
  - `grade_numeric`: `(float) $this->grade_numeric`
  - `grade_display`: `$this->grade_display`
  - `cum_laude`: `$this->cum_laude`
  - `recorded_date`: `$this->recorded_date->toDateString()`
  - `origin`: `$this->origin->value`
  - `feq_verification_hash`: `$this->feq_verification_hash`
  - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\CourseResource`**:
    - `id`: `$this->id`
    - `degree_program_id`: `$this->degree_program_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `ssd`: `$this->ssd`
    - `cfu_ects`: `$this->cfu_ects`
    - `workload_hours`: `$this->workload_hours`
    - `academic_year`: `$this->academic_year`
    - `semester`: `$this->semester`
    - `taf_or_category`: `$this->taf_or_category->value`
    - `is_mandatory`: `$this->is_mandatory`
    - `teacher_id`: `$this->teacher_id`
    - `teacher_name`: `$this->teacher_name`
    - `is_active`: `$this->is_active`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `ssd`: `$this->ssd`
  - `cfu_ects`: `$this->cfu_ects`
  - `workload_hours`: `$this->workload_hours`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `taf_or_category`: `$this->taf_or_category->value`
  - `is_mandatory`: `$this->is_mandatory`
  - `teacher_id`: `$this->teacher_id`
  - `teacher_name`: `$this->teacher_name`
  - `is_active`: `$this->is_active`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/transfer-in`

- **Route Name**: `university.careers.transfer-in`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@transferIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\TransferInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `institution`: `['required', 'string', 'max:160']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `['required', 'array', 'min:1', 'max:200']`
    - `items.*.course_module_id`: `['required', 'uuid']`
    - `items.*.credits`: `['nullable', 'integer', 'between:1,60']`
    - `items.*.grade`: `['nullable', 'numeric', 'between:0,30']`
    - `items.*.cum_laude`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/transfer-out`

- **Route Name**: `university.careers.transfer-out`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@transferOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\TransferOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `institution`: `['required', 'string', 'max:160']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/careers/{id}/tuition`

- **Route Name**: `university.careers.tuition`
- **Action**: `Modules\UniversitySis\Http\Controllers\TuitionController@forCareer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\TuitionFeeResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `assessment_id`: `$this->assessment_id`
  - `academic_year`: `$this->academic_year`
  - `regime`: `$this->regime->value`
  - `component`: `$this->component->value`
  - `no_tax_area_applied`: `$this->no_tax_area_applied`
  - `merit_cfu_by_aug10`: `$this->merit_cfu_by_aug10`
  - `merit_reduction_amount`: `(float) $this->merit_reduction_amount`
  - `dsu_scholarship_exempt`: `$this->dsu_scholarship_exempt`
  - `intercantonal_ciu_contribution_amount`: `$this->intercantonal_ciu_contribution_amount === null ? null : (float) $this->intercantonal_ciu_contribution_amount`
  - `intercantonal_debtor_canton`: `$this->intercantonal_debtor_canton`
  - `installment_number`: `$this->installment_number`
  - `installments_total`: `$this->installments_total`
  - `amount`: `(float) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `payment_status`: `$this->payment_status->value`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `pagopa_iuv_reference`: `$this->pagopa_iuv_reference`
  - `qr_bill_reference`: `$this->qr_bill_reference`
  - `reported_to_730_precompilato_at`: `$this->reported_to_730_precompilato_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/careers/{id}/tuition/assess`

- **Route Name**: `university.tuition.assess`
- **Action**: `Modules\UniversitySis\Http\Controllers\TuitionController@assess`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\AssessTuitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `academic_year`: `['required', 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `study_year`: `['nullable', 'integer', 'between:1,10']`
    - `merit_cfu_by_aug10`: `['nullable', 'integer', 'between:0,300']`
    - `dsu_scholarship_exempt`: `['sometimes', 'boolean']`
    - `installments`: `['nullable', 'integer', 'between:1,6']`
    - `isee_u_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `isee_u_protocol_inps`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\TuitionFeeResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `assessment_id`: `$this->assessment_id`
  - `academic_year`: `$this->academic_year`
  - `regime`: `$this->regime->value`
  - `component`: `$this->component->value`
  - `no_tax_area_applied`: `$this->no_tax_area_applied`
  - `merit_cfu_by_aug10`: `$this->merit_cfu_by_aug10`
  - `merit_reduction_amount`: `(float) $this->merit_reduction_amount`
  - `dsu_scholarship_exempt`: `$this->dsu_scholarship_exempt`
  - `intercantonal_ciu_contribution_amount`: `$this->intercantonal_ciu_contribution_amount === null ? null : (float) $this->intercantonal_ciu_contribution_amount`
  - `intercantonal_debtor_canton`: `$this->intercantonal_debtor_canton`
  - `installment_number`: `$this->installment_number`
  - `installments_total`: `$this->installments_total`
  - `amount`: `(float) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `payment_status`: `$this->payment_status->value`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `pagopa_iuv_reference`: `$this->pagopa_iuv_reference`
  - `qr_bill_reference`: `$this->qr_bill_reference`
  - `reported_to_730_precompilato_at`: `$this->reported_to_730_precompilato_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/courses`

- **Route Name**: `university.courses.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@courses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/courses`

- **Route Name**: `university.courses.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@storeCourse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveCourseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `degree_program_id`: `[$required, 'uuid']`
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `ssd`: `['nullable', 'string', 'max:20']`
    - `cfu_ects`: `[$required, 'integer', 'between:1,60']`
    - `workload_hours`: `['nullable', 'integer', 'between:1,1800']`
    - `academic_year`: `['sometimes', 'integer', 'between:1,8']`
    - `semester`: `['sometimes', 'integer', 'between:1,2']`
    - `taf_or_category`: `[$required, Rule::enum(CourseCategory::class)]`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `teacher_id`: `['nullable', 'uuid']`
    - `teacher_name`: `['nullable', 'string', 'max:160']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `ssd`: `$this->ssd`
  - `cfu_ects`: `$this->cfu_ects`
  - `workload_hours`: `$this->workload_hours`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `taf_or_category`: `$this->taf_or_category->value`
  - `is_mandatory`: `$this->is_mandatory`
  - `teacher_id`: `$this->teacher_id`
  - `teacher_name`: `$this->teacher_name`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/university/courses/{id}`

- **Route Name**: `university.courses.update`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@updateCourse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveCourseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `degree_program_id`: `[$required, 'uuid']`
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `ssd`: `['nullable', 'string', 'max:20']`
    - `cfu_ects`: `[$required, 'integer', 'between:1,60']`
    - `workload_hours`: `['nullable', 'integer', 'between:1,1800']`
    - `academic_year`: `['sometimes', 'integer', 'between:1,8']`
    - `semester`: `['sometimes', 'integer', 'between:1,2']`
    - `taf_or_category`: `[$required, Rule::enum(CourseCategory::class)]`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `teacher_id`: `['nullable', 'uuid']`
    - `teacher_name`: `['nullable', 'string', 'max:160']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `ssd`: `$this->ssd`
  - `cfu_ects`: `$this->cfu_ects`
  - `workload_hours`: `$this->workload_hours`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `taf_or_category`: `$this->taf_or_category->value`
  - `is_mandatory`: `$this->is_mandatory`
  - `teacher_id`: `$this->teacher_id`
  - `teacher_name`: `$this->teacher_name`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/university/courses/{id}`

- **Route Name**: `university.courses.destroy`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@destroyCourse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('course_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/dashboard`

- **Route Name**: `university.dashboard`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/exam-sessions`

- **Route Name**: `university.exam-sessions.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!Gate::allows('university.registrar'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/exam-sessions`

- **Route Name**: `university.exam-sessions.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `course_module_id`: `[$required, 'uuid']`
    - `academic_year`: `[$required, 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `session_name`: `[$required, 'string', 'max:120']`
    - `exam_date`: `[$required, 'date']`
    - `room`: `['nullable', 'string', 'max:60']`
    - `commission_president_id`: `['nullable', 'uuid']`
    - `commission_members`: `['nullable', 'array', 'max:12']`
    - `commission_members.*.name`: `['required', 'string', 'max:160']`
    - `commission_members.*.role`: `['nullable', 'string', 'max:40']`
    - `commission_members.*.user_id`: `['nullable', 'uuid']`
    - `decision_window_days`: `['nullable', 'integer', 'between:1,60']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamSessionResource`
  - `id`: `$this->id`
  - `course_module_id`: `$this->course_module_id`
  - `academic_year`: `$this->academic_year`
  - `session_name`: `$this->session_name`
  - `exam_date`: `$this->exam_date->toIso8601String()`
  - `room`: `$this->room`
  - `commission_president_id`: `$this->commission_president_id`
  - `commission_members_json`: `$this->commission_members_json`
  - `status`: `$this->status->value`
  - `decision_window_days`: `$this->decision_window_days`
  - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
  - `feq_signature_hash`: `$this->feq_signature_hash`
  - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
  - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
  - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\CourseResource`**:
    - `id`: `$this->id`
    - `degree_program_id`: `$this->degree_program_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `ssd`: `$this->ssd`
    - `cfu_ects`: `$this->cfu_ects`
    - `workload_hours`: `$this->workload_hours`
    - `academic_year`: `$this->academic_year`
    - `semester`: `$this->semester`
    - `taf_or_category`: `$this->taf_or_category->value`
    - `is_mandatory`: `$this->is_mandatory`
    - `teacher_id`: `$this->teacher_id`
    - `teacher_name`: `$this->teacher_name`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'course'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!Gate::allows('university.registrar') && (string) $course->teacher_id !== (string) $this->userId())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/university/exam-sessions/{id}`

- **Route Name**: `university.exam-sessions.update`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `course_module_id`: `[$required, 'uuid']`
    - `academic_year`: `[$required, 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `session_name`: `[$required, 'string', 'max:120']`
    - `exam_date`: `[$required, 'date']`
    - `room`: `['nullable', 'string', 'max:60']`
    - `commission_president_id`: `['nullable', 'uuid']`
    - `commission_members`: `['nullable', 'array', 'max:12']`
    - `commission_members.*.name`: `['required', 'string', 'max:160']`
    - `commission_members.*.role`: `['nullable', 'string', 'max:40']`
    - `commission_members.*.user_id`: `['nullable', 'uuid']`
    - `decision_window_days`: `['nullable', 'integer', 'between:1,60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamSessionResource`
  - `id`: `$this->id`
  - `course_module_id`: `$this->course_module_id`
  - `academic_year`: `$this->academic_year`
  - `session_name`: `$this->session_name`
  - `exam_date`: `$this->exam_date->toIso8601String()`
  - `room`: `$this->room`
  - `commission_president_id`: `$this->commission_president_id`
  - `commission_members_json`: `$this->commission_members_json`
  - `status`: `$this->status->value`
  - `decision_window_days`: `$this->decision_window_days`
  - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
  - `feq_signature_hash`: `$this->feq_signature_hash`
  - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
  - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
  - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\CourseResource`**:
    - `id`: `$this->id`
    - `degree_program_id`: `$this->degree_program_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `ssd`: `$this->ssd`
    - `cfu_ects`: `$this->cfu_ects`
    - `workload_hours`: `$this->workload_hours`
    - `academic_year`: `$this->academic_year`
    - `semester`: `$this->semester`
    - `taf_or_category`: `$this->taf_or_category->value`
    - `is_mandatory`: `$this->is_mandatory`
    - `teacher_id`: `$this->teacher_id`
    - `teacher_name`: `$this->teacher_name`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'course'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/university/exam-sessions/{id}`

- **Route Name**: `university.exam-sessions.destroy`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('session_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/exam-sessions/{id}/apply-silent-consent`

- **Route Name**: `university.exam-sessions.silent-consent`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@silentConsent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['accepted' => $handler->applySilentConsent($id)], $this->message('silent_consent_applied'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/exam-sessions/{id}/bookings`

- **Route Name**: `university.exam-sessions.bookings`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@bookings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamBookingResource`
  - `id`: `$this->id`
  - `exam_session_id`: `$this->exam_session_id`
  - `student_career_id`: `$this->student_career_id`
  - `anvur_survey_completed`: `$this->anvur_survey_completed`
  - `booking_status`: `$this->booking_status->value`
  - `raw_grade`: `$this->raw_grade === null ? null : (float) $this->raw_grade`
  - `grade_label`: `$this->grade_label`
  - `cum_laude`: `$this->cum_laude`
  - `is_passed`: `$this->is_passed`
  - `student_decision`: `$this->student_decision->value`
  - `decision_deadline_at`: `$this->decision_deadline_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `student`: `$this->whenLoaded('career', fn(): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name])`
  - `session`: `$this->whenLoaded('session', fn(): ExamSessionResource => new ExamSessionResource($this->session))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\ExamSessionResource`**:
    - `id`: `$this->id`
    - `course_module_id`: `$this->course_module_id`
    - `academic_year`: `$this->academic_year`
    - `session_name`: `$this->session_name`
    - `exam_date`: `$this->exam_date->toIso8601String()`
    - `room`: `$this->room`
    - `commission_president_id`: `$this->commission_president_id`
    - `commission_members_json`: `$this->commission_members_json`
    - `status`: `$this->status->value`
    - `decision_window_days`: `$this->decision_window_days`
    - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
    - `feq_signature_hash`: `$this->feq_signature_hash`
    - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
    - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
    - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/exam-sessions/{id}/bookings`

- **Route Name**: `university.exam-sessions.book`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@book`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\BookExamRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `career_id`: `['required', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamBookingResource`
  - `id`: `$this->id`
  - `exam_session_id`: `$this->exam_session_id`
  - `student_career_id`: `$this->student_career_id`
  - `anvur_survey_completed`: `$this->anvur_survey_completed`
  - `booking_status`: `$this->booking_status->value`
  - `raw_grade`: `$this->raw_grade === null ? null : (float) $this->raw_grade`
  - `grade_label`: `$this->grade_label`
  - `cum_laude`: `$this->cum_laude`
  - `is_passed`: `$this->is_passed`
  - `student_decision`: `$this->student_decision->value`
  - `decision_deadline_at`: `$this->decision_deadline_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `student`: `$this->whenLoaded('career', fn(): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name])`
  - `session`: `$this->whenLoaded('session', fn(): ExamSessionResource => new ExamSessionResource($this->session))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\ExamSessionResource`**:
    - `id`: `$this->id`
    - `course_module_id`: `$this->course_module_id`
    - `academic_year`: `$this->academic_year`
    - `session_name`: `$this->session_name`
    - `exam_date`: `$this->exam_date->toIso8601String()`
    - `room`: `$this->room`
    - `commission_president_id`: `$this->commission_president_id`
    - `commission_members_json`: `$this->commission_members_json`
    - `status`: `$this->status->value`
    - `decision_window_days`: `$this->decision_window_days`
    - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
    - `feq_signature_hash`: `$this->feq_signature_hash`
    - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
    - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
    - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/university/exam-sessions/{id}/close-booking`

- **Route Name**: `university.exam-sessions.close-booking`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@closeBooking`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamSessionResource`
  - `id`: `$this->id`
  - `course_module_id`: `$this->course_module_id`
  - `academic_year`: `$this->academic_year`
  - `session_name`: `$this->session_name`
  - `exam_date`: `$this->exam_date->toIso8601String()`
  - `room`: `$this->room`
  - `commission_president_id`: `$this->commission_president_id`
  - `commission_members_json`: `$this->commission_members_json`
  - `status`: `$this->status->value`
  - `decision_window_days`: `$this->decision_window_days`
  - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
  - `feq_signature_hash`: `$this->feq_signature_hash`
  - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
  - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
  - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\CourseResource`**:
    - `id`: `$this->id`
    - `degree_program_id`: `$this->degree_program_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `ssd`: `$this->ssd`
    - `cfu_ects`: `$this->cfu_ects`
    - `workload_hours`: `$this->workload_hours`
    - `academic_year`: `$this->academic_year`
    - `semester`: `$this->semester`
    - `taf_or_category`: `$this->taf_or_category->value`
    - `is_mandatory`: `$this->is_mandatory`
    - `teacher_id`: `$this->teacher_id`
    - `teacher_name`: `$this->teacher_name`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'course'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/exam-sessions/{id}/close-minutes`

- **Route Name**: `university.exam-sessions.close-minutes`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@closeMinutes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\CloseMinutesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signer_name`: `['required', 'string', 'max:160']`
    - `certificate_serial`: `['required', 'string', 'max:80']`
    - `certificate_issuer`: `['required', 'string', 'max:160']`
    - `confirm`: `['required', 'accepted']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamSessionResource`
  - `id`: `$this->id`
  - `course_module_id`: `$this->course_module_id`
  - `academic_year`: `$this->academic_year`
  - `session_name`: `$this->session_name`
  - `exam_date`: `$this->exam_date->toIso8601String()`
  - `room`: `$this->room`
  - `commission_president_id`: `$this->commission_president_id`
  - `commission_members_json`: `$this->commission_members_json`
  - `status`: `$this->status->value`
  - `decision_window_days`: `$this->decision_window_days`
  - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
  - `feq_signature_hash`: `$this->feq_signature_hash`
  - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
  - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
  - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\CourseResource`**:
    - `id`: `$this->id`
    - `degree_program_id`: `$this->degree_program_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `ssd`: `$this->ssd`
    - `cfu_ects`: `$this->cfu_ects`
    - `workload_hours`: `$this->workload_hours`
    - `academic_year`: `$this->academic_year`
    - `semester`: `$this->semester`
    - `taf_or_category`: `$this->taf_or_category->value`
    - `is_mandatory`: `$this->is_mandatory`
    - `teacher_id`: `$this->teacher_id`
    - `teacher_name`: `$this->teacher_name`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'course'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/exam-sessions/{id}/eligibility`

- **Route Name**: `university.exam-sessions.eligibility`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@eligibility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new ValidateExamBookingEligibilityQuery($career->id, $id)), $this->message('eligibility_checked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/university/exam-sessions/{id}/grades`

- **Route Name**: `university.exam-sessions.grades`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@grades`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\EnterGradesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `grades`: `['required', 'array', 'min:1', 'max:500']`
    - `grades.*.booking_id`: `['required', 'uuid']`
    - `grades.*.grade`: `['present', 'nullable', 'numeric', 'min:0', 'max:110']`
    - `grades.*.cum_laude`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamBookingResource`
  - `id`: `$this->id`
  - `exam_session_id`: `$this->exam_session_id`
  - `student_career_id`: `$this->student_career_id`
  - `anvur_survey_completed`: `$this->anvur_survey_completed`
  - `booking_status`: `$this->booking_status->value`
  - `raw_grade`: `$this->raw_grade === null ? null : (float) $this->raw_grade`
  - `grade_label`: `$this->grade_label`
  - `cum_laude`: `$this->cum_laude`
  - `is_passed`: `$this->is_passed`
  - `student_decision`: `$this->student_decision->value`
  - `decision_deadline_at`: `$this->decision_deadline_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `student`: `$this->whenLoaded('career', fn(): array => ['matricola_number' => $this->career?->matricola_number, 'first_name' => $this->career?->first_name, 'last_name' => $this->career?->last_name])`
  - `session`: `$this->whenLoaded('session', fn(): ExamSessionResource => new ExamSessionResource($this->session))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\ExamSessionResource`**:
    - `id`: `$this->id`
    - `course_module_id`: `$this->course_module_id`
    - `academic_year`: `$this->academic_year`
    - `session_name`: `$this->session_name`
    - `exam_date`: `$this->exam_date->toIso8601String()`
    - `room`: `$this->room`
    - `commission_president_id`: `$this->commission_president_id`
    - `commission_members_json`: `$this->commission_members_json`
    - `status`: `$this->status->value`
    - `decision_window_days`: `$this->decision_window_days`
    - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
    - `feq_signature_hash`: `$this->feq_signature_hash`
    - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
    - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
    - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/exam-sessions/{id}/publish-grades`

- **Route Name**: `university.exam-sessions.publish`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ExamSessionResource`
  - `id`: `$this->id`
  - `course_module_id`: `$this->course_module_id`
  - `academic_year`: `$this->academic_year`
  - `session_name`: `$this->session_name`
  - `exam_date`: `$this->exam_date->toIso8601String()`
  - `room`: `$this->room`
  - `commission_president_id`: `$this->commission_president_id`
  - `commission_members_json`: `$this->commission_members_json`
  - `status`: `$this->status->value`
  - `decision_window_days`: `$this->decision_window_days`
  - `grades_published_at`: `$this->grades_published_at?->toIso8601String()`
  - `feq_signature_hash`: `$this->feq_signature_hash`
  - `feq_signed_at`: `$this->feq_signed_at?->toIso8601String()`
  - `feq_signer_certificate_meta`: `$this->feq_signer_certificate_meta`
  - `course`: `$this->whenLoaded('course', fn(): CourseResource => new CourseResource($this->course))`
  - **Nested Resource `Modules\UniversitySis\Http\Resources\CourseResource`**:
    - `id`: `$this->id`
    - `degree_program_id`: `$this->degree_program_id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `ssd`: `$this->ssd`
    - `cfu_ects`: `$this->cfu_ects`
    - `workload_hours`: `$this->workload_hours`
    - `academic_year`: `$this->academic_year`
    - `semester`: `$this->semester`
    - `taf_or_category`: `$this->taf_or_category->value`
    - `is_mandatory`: `$this->is_mandatory`
    - `teacher_id`: `$this->teacher_id`
    - `teacher_name`: `$this->teacher_name`
    - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'course'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/exam-sessions/{id}/verify-seal`

- **Route Name**: `university.exam-sessions.verify-seal`
- **Action**: `Modules\UniversitySis\Http\Controllers\ExamController@verifySeal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['valid' => $handler->verify($id)], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/exports/{kind}`

- **Route Name**: `university.exports`
- **Action**: `Modules\UniversitySis\Http\Controllers\TuitionController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `kind`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\ExportRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->merge(['kind' => (string) $this->route('kind')]);`
  - **Regole**:
    - `academic_year`: `['required_if:kind,ans_mur,sius_shis,ciu_invoice', 'nullable', 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `tax_year`: `['required_if:kind,precompilato_730', 'nullable', 'integer', 'between:2000,2100']`
    - `institution_code`: `['nullable', 'string', 'max:30']`
    - `include_reported`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->export($exportKind, $request->validated()), $this->message('export_ready'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/me`

- **Route Name**: `university.me`
- **Action**: `Modules\UniversitySis\Http\Controllers\CareerController@me`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CareerResource`
  - `id`: `$this->id`
  - `matricola_number`: `$this->matricola_number`
  - `sius_federal_id_ch`: `$this->sius_federal_id_ch`
  - `contact_id`: `$this->contact_id`
  - `user_id`: `$this->user_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `degree_program_id`: `$this->degree_program_id`
  - `cohort_year`: `$this->cohort_year`
  - `enrollment_status`: `$this->enrollment_status->value`
  - `admission_score`: `$this->admission_score === null ? null : (float) $this->admission_score`
  - `admission_rank`: `$this->admission_rank`
  - `tax_domicile_country`: `$this->tax_domicile_country`
  - `swiss_canton_of_origin`: `$this->swiss_canton_of_origin`
  - `isee_u_value`: `$this->isee_u_value === null ? null : (float) $this->isee_u_value`
  - `isee_u_protocol_inps`: `$this->isee_u_protocol_inps`
  - `arithmetic_gpa`: `$this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa`
  - `weighted_gpa`: `$this->weighted_gpa === null ? null : (float) $this->weighted_gpa`
  - `projected_graduation_base`: `$this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base`
  - `earned_credits_cfu_ects`: `$this->earned_credits_cfu_ects`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/mobility`

- **Route Name**: `university.mobility.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/mobility/{id}/approve`

- **Route Name**: `university.mobility.approve`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\MobilityResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `programme`: `$this->programme->value`
  - `host_institution_name`: `$this->host_institution_name`
  - `host_country`: `$this->host_country`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `status`: `$this->status->value`
  - `ola_learning_agreement_json`: `$this->ola_learning_agreement_json`
  - `tor_transcript_json`: `$this->tor_transcript_json`
  - `ects_grade_conversion_table_json`: `$this->ects_grade_conversion_table_json`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/mobility/{id}/recognize`

- **Route Name**: `university.mobility.recognize`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@recognize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\MobilityResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `programme`: `$this->programme->value`
  - `host_institution_name`: `$this->host_institution_name`
  - `host_country`: `$this->host_country`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `status`: `$this->status->value`
  - `ola_learning_agreement_json`: `$this->ola_learning_agreement_json`
  - `tor_transcript_json`: `$this->tor_transcript_json`
  - `ects_grade_conversion_table_json`: `$this->ects_grade_conversion_table_json`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/mobility/{id}/reject`

- **Route Name**: `university.mobility.reject`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\RejectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\MobilityResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `programme`: `$this->programme->value`
  - `host_institution_name`: `$this->host_institution_name`
  - `host_country`: `$this->host_country`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `status`: `$this->status->value`
  - `ola_learning_agreement_json`: `$this->ola_learning_agreement_json`
  - `tor_transcript_json`: `$this->tor_transcript_json`
  - `ects_grade_conversion_table_json`: `$this->ects_grade_conversion_table_json`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/mobility/{id}/submit`

- **Route Name**: `university.mobility.submit`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\MobilityResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `programme`: `$this->programme->value`
  - `host_institution_name`: `$this->host_institution_name`
  - `host_country`: `$this->host_country`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `status`: `$this->status->value`
  - `ola_learning_agreement_json`: `$this->ola_learning_agreement_json`
  - `tor_transcript_json`: `$this->tor_transcript_json`
  - `ects_grade_conversion_table_json`: `$this->ects_grade_conversion_table_json`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/mobility/{id}/tor`

- **Route Name**: `university.mobility.tor`
- **Action**: `Modules\UniversitySis\Http\Controllers\MobilityController@tor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\TranscriptOfRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `issued_at`: `['nullable', 'date']`
    - `courses`: `['required', 'array', 'min:1', 'max:60']`
    - `courses.*.host_code`: `['required', 'string', 'max:40']`
    - `courses.*.name`: `['nullable', 'string', 'max:190']`
    - `courses.*.ects`: `['required', 'numeric', 'between:0.5,60']`
    - `courses.*.ects_grade`: `['required', 'in:A,B,C,D,E,F']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\MobilityResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `programme`: `$this->programme->value`
  - `host_institution_name`: `$this->host_institution_name`
  - `host_country`: `$this->host_country`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `status`: `$this->status->value`
  - `ola_learning_agreement_json`: `$this->ola_learning_agreement_json`
  - `tor_transcript_json`: `$this->tor_transcript_json`
  - `ects_grade_conversion_table_json`: `$this->ects_grade_conversion_table_json`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/prerequisites`

- **Route Name**: `university.prerequisites.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@storePrerequisite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SavePrerequisiteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `course_module_id`: `['required', 'uuid']`
    - `prerequisite_course_module_id`: `['required', 'uuid', 'different:course_module_id']`
    - `rule_type`: `['sometimes', Rule::enum(PrerequisiteRule::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\PrerequisiteResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `course_module_id`: `$this->course_module_id`
  - `prerequisite_course_module_id`: `$this->prerequisite_course_module_id`
  - `rule_type`: `$this->rule_type->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/university/prerequisites/{id}`

- **Route Name**: `university.prerequisites.destroy`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@destroyPrerequisite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('prerequisite_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/programs`

- **Route Name**: `university.programs.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/programs`

- **Route Name**: `university.programs.store`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveProgramRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `level`: `[$required, Rule::enum(DegreeLevel::class)]`
    - `jurisdiction`: `[$required, Rule::enum(Jurisdiction::class)]`
    - `ministerial_class`: `['nullable', 'string', 'max:20']`
    - `sius_federal_code`: `['nullable', 'string', 'max:30']`
    - `academic_year_cohort`: `[$required, 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `required_credits_cfu_ects`: `[$required, 'integer', 'between:1,600']`
    - `standard_duration_years`: `['sometimes', 'integer', 'between:1,8']`
    - `degree_scale`: `[$required, Rule::enum(GradeScale::class)]`
    - `graduation_formula`: `['nullable', 'array']`
    - `graduation_formula.worst_cfu_drop`: `['nullable', 'integer', 'min:0', 'max:60']`
    - `graduation_formula.in_course_bonus`: `['nullable', 'numeric', 'min:0', 'max:10']`
    - `graduation_formula.honors_bonus_per_laude`: `['nullable', 'numeric', 'min:0', 'max:5']`
    - `graduation_formula.honors_bonus_cap`: `['nullable', 'numeric', 'min:0', 'max:10']`
    - `graduation_formula.thesis_weight_ch`: `['nullable', 'numeric', 'min:0', 'max:1']`
    - `graduation_formula.ch_rounding_step`: `['nullable', 'numeric', 'in:0.1,0.25,0.5']`
    - `graduation_formula.max_commission_bonus`: `['nullable', 'numeric', 'min:0', 'max:20']`
    - `graduation_formula.final_exam_credits`: `['nullable', 'integer', 'min:0', 'max:60']`
    - `credit_rules`: `['nullable', 'array', 'max:12']`
    - `credit_rules.*.category`: `['required', 'string', 'max:20']`
    - `credit_rules.*.min`: `['required', 'integer', 'min:0', 'max:600']`
    - `credit_rules.*.max`: `['nullable', 'integer', 'min:0', 'max:600']`
    - `tuition_config`: `['nullable', 'array']`
    - `field_group`: `['nullable', 'string', 'in:humanities,sciences,engineering,medicine']`
    - `host_canton`: `['nullable', 'string', 'size:2']`
    - `creditor_fiscal_code`: `['nullable', 'string', 'regex:/^\d{11}$/']`
    - `creditor_iban`: `['nullable', 'string', 'max:34']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ProgramResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `level`: `$this->level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `ministerial_class`: `$this->ministerial_class`
  - `sius_federal_code`: `$this->sius_federal_code`
  - `academic_year_cohort`: `$this->academic_year_cohort`
  - `required_credits_cfu_ects`: `$this->required_credits_cfu_ects`
  - `standard_duration_years`: `$this->standard_duration_years`
  - `degree_scale`: `$this->degree_scale->value`
  - `graduation_formula`: `$this->graduation_formula`
  - `credit_rules`: `$this->credit_rules`
  - `tuition_config`: `$this->tuition_config`
  - `field_group`: `$this->field_group`
  - `host_canton`: `$this->host_canton`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_iban`: `$this->creditor_iban`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/programs/{id}`

- **Route Name**: `university.programs.show`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ProgramResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `level`: `$this->level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `ministerial_class`: `$this->ministerial_class`
  - `sius_federal_code`: `$this->sius_federal_code`
  - `academic_year_cohort`: `$this->academic_year_cohort`
  - `required_credits_cfu_ects`: `$this->required_credits_cfu_ects`
  - `standard_duration_years`: `$this->standard_duration_years`
  - `degree_scale`: `$this->degree_scale->value`
  - `graduation_formula`: `$this->graduation_formula`
  - `credit_rules`: `$this->credit_rules`
  - `tuition_config`: `$this->tuition_config`
  - `field_group`: `$this->field_group`
  - `host_canton`: `$this->host_canton`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_iban`: `$this->creditor_iban`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/university/programs/{id}`

- **Route Name**: `university.programs.update`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveProgramRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:160']`
    - `level`: `[$required, Rule::enum(DegreeLevel::class)]`
    - `jurisdiction`: `[$required, Rule::enum(Jurisdiction::class)]`
    - `ministerial_class`: `['nullable', 'string', 'max:20']`
    - `sius_federal_code`: `['nullable', 'string', 'max:30']`
    - `academic_year_cohort`: `[$required, 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `required_credits_cfu_ects`: `[$required, 'integer', 'between:1,600']`
    - `standard_duration_years`: `['sometimes', 'integer', 'between:1,8']`
    - `degree_scale`: `[$required, Rule::enum(GradeScale::class)]`
    - `graduation_formula`: `['nullable', 'array']`
    - `graduation_formula.worst_cfu_drop`: `['nullable', 'integer', 'min:0', 'max:60']`
    - `graduation_formula.in_course_bonus`: `['nullable', 'numeric', 'min:0', 'max:10']`
    - `graduation_formula.honors_bonus_per_laude`: `['nullable', 'numeric', 'min:0', 'max:5']`
    - `graduation_formula.honors_bonus_cap`: `['nullable', 'numeric', 'min:0', 'max:10']`
    - `graduation_formula.thesis_weight_ch`: `['nullable', 'numeric', 'min:0', 'max:1']`
    - `graduation_formula.ch_rounding_step`: `['nullable', 'numeric', 'in:0.1,0.25,0.5']`
    - `graduation_formula.max_commission_bonus`: `['nullable', 'numeric', 'min:0', 'max:20']`
    - `graduation_formula.final_exam_credits`: `['nullable', 'integer', 'min:0', 'max:60']`
    - `credit_rules`: `['nullable', 'array', 'max:12']`
    - `credit_rules.*.category`: `['required', 'string', 'max:20']`
    - `credit_rules.*.min`: `['required', 'integer', 'min:0', 'max:600']`
    - `credit_rules.*.max`: `['nullable', 'integer', 'min:0', 'max:600']`
    - `tuition_config`: `['nullable', 'array']`
    - `field_group`: `['nullable', 'string', 'in:humanities,sciences,engineering,medicine']`
    - `host_canton`: `['nullable', 'string', 'size:2']`
    - `creditor_fiscal_code`: `['nullable', 'string', 'regex:/^\d{11}$/']`
    - `creditor_iban`: `['nullable', 'string', 'max:34']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ProgramResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `level`: `$this->level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `ministerial_class`: `$this->ministerial_class`
  - `sius_federal_code`: `$this->sius_federal_code`
  - `academic_year_cohort`: `$this->academic_year_cohort`
  - `required_credits_cfu_ects`: `$this->required_credits_cfu_ects`
  - `standard_duration_years`: `$this->standard_duration_years`
  - `degree_scale`: `$this->degree_scale->value`
  - `graduation_formula`: `$this->graduation_formula`
  - `credit_rules`: `$this->credit_rules`
  - `tuition_config`: `$this->tuition_config`
  - `field_group`: `$this->field_group`
  - `host_canton`: `$this->host_canton`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_iban`: `$this->creditor_iban`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/university/programs/{id}`

- **Route Name**: `university.programs.destroy`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('program_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/programs/{id}/catalog`

- **Route Name**: `university.programs.catalog`
- **Action**: `Modules\UniversitySis\Http\Controllers\ProgramController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `ssd`: `$this->ssd`
  - `cfu_ects`: `$this->cfu_ects`
  - `workload_hours`: `$this->workload_hours`
  - `academic_year`: `$this->academic_year`
  - `semester`: `$this->semester`
  - `taf_or_category`: `$this->taf_or_category->value`
  - `is_mandatory`: `$this->is_mandatory`
  - `teacher_id`: `$this->teacher_id`
  - `teacher_name`: `$this->teacher_name`
  - `is_active`: `$this->is_active`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\PrerequisiteResource`
  - `id`: `$this->id`
  - `degree_program_id`: `$this->degree_program_id`
  - `course_module_id`: `$this->course_module_id`
  - `prerequisite_course_module_id`: `$this->prerequisite_course_module_id`
  - `rule_type`: `$this->rule_type->value`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ProgramResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `level`: `$this->level->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `ministerial_class`: `$this->ministerial_class`
  - `sius_federal_code`: `$this->sius_federal_code`
  - `academic_year_cohort`: `$this->academic_year_cohort`
  - `required_credits_cfu_ects`: `$this->required_credits_cfu_ects`
  - `standard_duration_years`: `$this->standard_duration_years`
  - `degree_scale`: `$this->degree_scale->value`
  - `graduation_formula`: `$this->graduation_formula`
  - `credit_rules`: `$this->credit_rules`
  - `tuition_config`: `$this->tuition_config`
  - `field_group`: `$this->field_group`
  - `host_canton`: `$this->host_canton`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_iban`: `$this->creditor_iban`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/study-plans`

- **Route Name**: `university.study-plans.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/university/study-plans/{id}`

- **Route Name**: `university.study-plans.update`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\SaveStudyPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `academic_year`: `[$required, 'string', 'regex:/^\d{4}\/\d{4}$/']`
    - `curriculum`: `['nullable', 'string', 'max:120']`
    - `course_ids`: `['required', 'array', 'max:200']`
    - `course_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\StudyPlanResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `academic_year`: `$this->academic_year`
  - `status`: `$this->status->value`
  - `curriculum`: `$this->curriculum`
  - `selected_course_ids`: `$this->selected_course_ids`
  - `total_credits`: `$this->total_credits`
  - `validation_diagnostics`: `$this->validation_diagnostics`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/study-plans/{id}/approve`

- **Route Name**: `university.study-plans.approve`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\StudyPlanResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `academic_year`: `$this->academic_year`
  - `status`: `$this->status->value`
  - `curriculum`: `$this->curriculum`
  - `selected_course_ids`: `$this->selected_course_ids`
  - `total_credits`: `$this->total_credits`
  - `validation_diagnostics`: `$this->validation_diagnostics`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/study-plans/{id}/reject`

- **Route Name**: `university.study-plans.reject`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\RejectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\StudyPlanResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `academic_year`: `$this->academic_year`
  - `status`: `$this->status->value`
  - `curriculum`: `$this->curriculum`
  - `selected_course_ids`: `$this->selected_course_ids`
  - `total_credits`: `$this->total_credits`
  - `validation_diagnostics`: `$this->validation_diagnostics`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/study-plans/{id}/submit`

- **Route Name**: `university.study-plans.submit`
- **Action**: `Modules\UniversitySis\Http\Controllers\StudyPlanController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\StudyPlanResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `academic_year`: `$this->academic_year`
  - `status`: `$this->status->value`
  - `curriculum`: `$this->curriculum`
  - `selected_course_ids`: `$this->selected_course_ids`
  - `total_credits`: `$this->total_credits`
  - `validation_diagnostics`: `$this->validation_diagnostics`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/thesis`

- **Route Name**: `university.thesis.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/thesis/{id}/approve-supervisor`

- **Route Name**: `university.thesis.approve`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ThesisResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `thesis_title`: `$this->thesis_title`
  - `supervisor_teacher_id`: `$this->supervisor_teacher_id`
  - `co_supervisor_name`: `$this->co_supervisor_name`
  - `status`: `$this->status->value`
  - `plagiarism_similarity_score`: `$this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score`
  - `plagiarism_checked_at`: `$this->plagiarism_checked_at?->toIso8601String()`
  - `pdfa_sha256`: `$this->pdfa_sha256`
  - `has_pdfa`: `$this->pdfa_file_path !== null`
  - `supervisor_approved_at`: `$this->supervisor_approved_at?->toIso8601String()`
  - `graduation_session_date`: `$this->graduation_session_date?->toDateString()`
  - `starting_weighted_base_110`: `$this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110`
  - `commission_bonus_points`: `$this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points`
  - `commission_laude`: `$this->commission_laude`
  - `final_grade_display`: `$this->final_grade_display`
  - `final_grade_numeric`: `$this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric`
  - `virtual_stamp_duty_auth`: `$this->virtual_stamp_duty_auth`
  - `minutes_closed_at`: `$this->minutes_closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/thesis/{id}/deposit`

- **Route Name**: `university.thesis.deposit`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@deposit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\DepositThesisRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:pdf', 'max:51200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ThesisResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `thesis_title`: `$this->thesis_title`
  - `supervisor_teacher_id`: `$this->supervisor_teacher_id`
  - `co_supervisor_name`: `$this->co_supervisor_name`
  - `status`: `$this->status->value`
  - `plagiarism_similarity_score`: `$this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score`
  - `plagiarism_checked_at`: `$this->plagiarism_checked_at?->toIso8601String()`
  - `pdfa_sha256`: `$this->pdfa_sha256`
  - `has_pdfa`: `$this->pdfa_file_path !== null`
  - `supervisor_approved_at`: `$this->supervisor_approved_at?->toIso8601String()`
  - `graduation_session_date`: `$this->graduation_session_date?->toDateString()`
  - `starting_weighted_base_110`: `$this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110`
  - `commission_bonus_points`: `$this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points`
  - `commission_laude`: `$this->commission_laude`
  - `final_grade_display`: `$this->final_grade_display`
  - `final_grade_numeric`: `$this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric`
  - `virtual_stamp_duty_auth`: `$this->virtual_stamp_duty_auth`
  - `minutes_closed_at`: `$this->minutes_closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/thesis/{id}/diploma-supplement`

- **Route Name**: `university.thesis.diploma-supplement`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@supplement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\DiplomaSupplementResource`
  - `id`: `$this->id`
  - `thesis_graduation_id`: `$this->thesis_graduation_id`
  - `student_career_id`: `$this->student_career_id`
  - `primary_language`: `$this->primary_language`
  - `secondary_language`: `$this->secondary_language`
  - `sections`: `$this->structured_sections_1_to_8_json`
  - `open_badge`: `$this->open_badge_jsonld`
  - `verifiable_credential_hash`: `$this->verifiable_credential_hash`
  - `issued_at`: `$this->issued_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->query('format') === 'html')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/thesis/{id}/graduate`

- **Route Name**: `university.thesis.graduate`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@graduate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\IssueDegreeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `graduation_date`: `['required', 'date_format:Y-m-d']`
    - `commission_bonus_points`: `['sometimes', 'numeric', 'between:0,20']`
    - `commission_laude`: `['sometimes', 'boolean']`
    - `primary_language`: `['required', 'in:it,de,fr']`
    - `virtual_stamp_duty_auth`: `['nullable', 'string', 'max:60']`
    - `thesis_grade`: `['nullable', 'numeric', 'between:1,6']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ThesisResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `thesis_title`: `$this->thesis_title`
  - `supervisor_teacher_id`: `$this->supervisor_teacher_id`
  - `co_supervisor_name`: `$this->co_supervisor_name`
  - `status`: `$this->status->value`
  - `plagiarism_similarity_score`: `$this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score`
  - `plagiarism_checked_at`: `$this->plagiarism_checked_at?->toIso8601String()`
  - `pdfa_sha256`: `$this->pdfa_sha256`
  - `has_pdfa`: `$this->pdfa_file_path !== null`
  - `supervisor_approved_at`: `$this->supervisor_approved_at?->toIso8601String()`
  - `graduation_session_date`: `$this->graduation_session_date?->toDateString()`
  - `starting_weighted_base_110`: `$this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110`
  - `commission_bonus_points`: `$this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points`
  - `commission_laude`: `$this->commission_laude`
  - `final_grade_display`: `$this->final_grade_display`
  - `final_grade_numeric`: `$this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric`
  - `virtual_stamp_duty_auth`: `$this->virtual_stamp_duty_auth`
  - `minutes_closed_at`: `$this->minutes_closed_at?->toIso8601String()`
- **JsonResource**: `Modules\UniversitySis\Http\Resources\DiplomaSupplementResource`
  - `id`: `$this->id`
  - `thesis_graduation_id`: `$this->thesis_graduation_id`
  - `student_career_id`: `$this->student_career_id`
  - `primary_language`: `$this->primary_language`
  - `secondary_language`: `$this->secondary_language`
  - `sections`: `$this->structured_sections_1_to_8_json`
  - `open_badge`: `$this->open_badge_jsonld`
  - `verifiable_credential_hash`: `$this->verifiable_credential_hash`
  - `issued_at`: `$this->issued_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/thesis/{id}/open-badge`

- **Route Name**: `university.thesis.open-badge`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@openBadge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis_student`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/thesis/{id}/plagiarism`

- **Route Name**: `university.thesis.plagiarism`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@plagiarism`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\PlagiarismRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `similarity_score`: `['required', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ThesisResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `thesis_title`: `$this->thesis_title`
  - `supervisor_teacher_id`: `$this->supervisor_teacher_id`
  - `co_supervisor_name`: `$this->co_supervisor_name`
  - `status`: `$this->status->value`
  - `plagiarism_similarity_score`: `$this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score`
  - `plagiarism_checked_at`: `$this->plagiarism_checked_at?->toIso8601String()`
  - `pdfa_sha256`: `$this->pdfa_sha256`
  - `has_pdfa`: `$this->pdfa_file_path !== null`
  - `supervisor_approved_at`: `$this->supervisor_approved_at?->toIso8601String()`
  - `graduation_session_date`: `$this->graduation_session_date?->toDateString()`
  - `starting_weighted_base_110`: `$this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110`
  - `commission_bonus_points`: `$this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points`
  - `commission_laude`: `$this->commission_laude`
  - `final_grade_display`: `$this->final_grade_display`
  - `final_grade_numeric`: `$this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric`
  - `virtual_stamp_duty_auth`: `$this->virtual_stamp_duty_auth`
  - `minutes_closed_at`: `$this->minutes_closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/thesis/{id}/schedule`

- **Route Name**: `university.thesis.schedule`
- **Action**: `Modules\UniversitySis\Http\Controllers\GraduationController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\ScheduleGraduationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `graduation_session_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\ThesisResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `thesis_title`: `$this->thesis_title`
  - `supervisor_teacher_id`: `$this->supervisor_teacher_id`
  - `co_supervisor_name`: `$this->co_supervisor_name`
  - `status`: `$this->status->value`
  - `plagiarism_similarity_score`: `$this->plagiarism_similarity_score === null ? null : (float) $this->plagiarism_similarity_score`
  - `plagiarism_checked_at`: `$this->plagiarism_checked_at?->toIso8601String()`
  - `pdfa_sha256`: `$this->pdfa_sha256`
  - `has_pdfa`: `$this->pdfa_file_path !== null`
  - `supervisor_approved_at`: `$this->supervisor_approved_at?->toIso8601String()`
  - `graduation_session_date`: `$this->graduation_session_date?->toDateString()`
  - `starting_weighted_base_110`: `$this->starting_weighted_base_110 === null ? null : (float) $this->starting_weighted_base_110`
  - `commission_bonus_points`: `$this->commission_bonus_points === null ? null : (float) $this->commission_bonus_points`
  - `commission_laude`: `$this->commission_laude`
  - `final_grade_display`: `$this->final_grade_display`
  - `final_grade_numeric`: `$this->final_grade_numeric === null ? null : (float) $this->final_grade_numeric`
  - `virtual_stamp_duty_auth`: `$this->virtual_stamp_duty_auth`
  - `minutes_closed_at`: `$this->minutes_closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/university/tuition`

- **Route Name**: `university.tuition.index`
- **Action**: `Modules\UniversitySis\Http\Controllers\TuitionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/tuition/sweep-overdue`

- **Route Name**: `university.tuition.sweep-overdue`
- **Action**: `Modules\UniversitySis\Http\Controllers\TuitionController@sweepOverdue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['flagged' => $handler->sweepOverdue()], $this->message('overdue_swept'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/university/tuition/{id}/mark-paid`

- **Route Name**: `university.tuition.mark-paid`
- **Action**: `Modules\UniversitySis\Http\Controllers\TuitionController@markPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:university_sis`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\UniversitySis\Http\Requests\MarkPaidRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\UniversitySis\Http\Resources\TuitionFeeResource`
  - `id`: `$this->id`
  - `student_career_id`: `$this->student_career_id`
  - `assessment_id`: `$this->assessment_id`
  - `academic_year`: `$this->academic_year`
  - `regime`: `$this->regime->value`
  - `component`: `$this->component->value`
  - `no_tax_area_applied`: `$this->no_tax_area_applied`
  - `merit_cfu_by_aug10`: `$this->merit_cfu_by_aug10`
  - `merit_reduction_amount`: `(float) $this->merit_reduction_amount`
  - `dsu_scholarship_exempt`: `$this->dsu_scholarship_exempt`
  - `intercantonal_ciu_contribution_amount`: `$this->intercantonal_ciu_contribution_amount === null ? null : (float) $this->intercantonal_ciu_contribution_amount`
  - `intercantonal_debtor_canton`: `$this->intercantonal_debtor_canton`
  - `installment_number`: `$this->installment_number`
  - `installments_total`: `$this->installments_total`
  - `amount`: `(float) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `payment_status`: `$this->payment_status->value`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `pagopa_iuv_reference`: `$this->pagopa_iuv_reference`
  - `qr_bill_reference`: `$this->qr_bill_reference`
  - `reported_to_730_precompilato_at`: `$this->reported_to_730_precompilato_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

