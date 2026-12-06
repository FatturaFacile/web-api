# Modulo: TALENT LEARNING

Totale endpoint: **69**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/talent-learning/certificates` | `api.v1.talent-learning.certificates.index` | `Modules\TalentLearning\Http\Controllers\CertificateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/compensation/cycles` | `api.v1.talent-learning.compensation.cycles.index` | `Modules\TalentLearning\Http\Controllers\CompCycleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/cycles` | `api.v1.talent-learning.compensation.cycles.store` | `Modules\TalentLearning\Http\Controllers\CompCycleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/compensation/cycles/{id}` | `api.v1.talent-learning.compensation.cycles.show` | `Modules\TalentLearning\Http\Controllers\CompCycleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `PUT` | `/api/v1/talent-learning/compensation/cycles/{id}` | `api.v1.talent-learning.compensation.cycles.update` | `Modules\TalentLearning\Http\Controllers\CompCycleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `DELETE` | `/api/v1/talent-learning/compensation/cycles/{id}` | `api.v1.talent-learning.compensation.cycles.destroy` | `Modules\TalentLearning\Http\Controllers\CompCycleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/cycles/{id}/close` | `api.v1.talent-learning.compensation.cycles.close` | `Modules\TalentLearning\Http\Controllers\CompCycleController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `PUT` | `/api/v1/talent-learning/compensation/cycles/{id}/guidelines` | `api.v1.talent-learning.compensation.cycles.guidelines` | `Modules\TalentLearning\Http\Controllers\CompCycleController@guidelines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/cycles/{id}/open` | `api.v1.talent-learning.compensation.cycles.open` | `Modules\TalentLearning\Http\Controllers\CompCycleController@open` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/compensation/cycles/{id}/summary` | `api.v1.talent-learning.compensation.cycles.summary` | `Modules\TalentLearning\Http\Controllers\CompCycleController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/compensation/pools` | `api.v1.talent-learning.compensation.pools.index` | `Modules\TalentLearning\Http\Controllers\BudgetPoolController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/pools` | `api.v1.talent-learning.compensation.pools.store` | `Modules\TalentLearning\Http\Controllers\BudgetPoolController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/compensation/pools/{id}` | `api.v1.talent-learning.compensation.pools.show` | `Modules\TalentLearning\Http\Controllers\BudgetPoolController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `PUT` | `/api/v1/talent-learning/compensation/pools/{id}` | `api.v1.talent-learning.compensation.pools.update` | `Modules\TalentLearning\Http\Controllers\BudgetPoolController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `DELETE` | `/api/v1/talent-learning/compensation/pools/{id}` | `api.v1.talent-learning.compensation.pools.destroy` | `Modules\TalentLearning\Http\Controllers\BudgetPoolController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/compensation/proposals` | `api.v1.talent-learning.compensation.proposals.index` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/proposals` | `api.v1.talent-learning.compensation.proposals.store` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/compensation/proposals/{id}` | `api.v1.talent-learning.compensation.proposals.show` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `PUT` | `/api/v1/talent-learning/compensation/proposals/{id}` | `api.v1.talent-learning.compensation.proposals.update` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `DELETE` | `/api/v1/talent-learning/compensation/proposals/{id}` | `api.v1.talent-learning.compensation.proposals.destroy` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/proposals/{id}/approve` | `api.v1.talent-learning.compensation.proposals.approve` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/proposals/{id}/reject` | `api.v1.talent-learning.compensation.proposals.reject` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/compensation/proposals/{id}/submit` | `api.v1.talent-learning.compensation.proposals.submit` | `Modules\TalentLearning\Http\Controllers\MeritProposalController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/compliance` | `api.v1.talent-learning.compliance` | `Modules\TalentLearning\Http\Controllers\ComplianceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/courses` | `api.v1.talent-learning.courses.index` | `Modules\TalentLearning\Http\Controllers\CourseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/courses` | `api.v1.talent-learning.courses.store` | `Modules\TalentLearning\Http\Controllers\CourseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/courses/{id}` | `api.v1.talent-learning.courses.show` | `Modules\TalentLearning\Http\Controllers\CourseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `PUT` | `/api/v1/talent-learning/courses/{id}` | `api.v1.talent-learning.courses.update` | `Modules\TalentLearning\Http\Controllers\CourseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `DELETE` | `/api/v1/talent-learning/courses/{id}` | `api.v1.talent-learning.courses.destroy` | `Modules\TalentLearning\Http\Controllers\CourseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/courses/{id}/archive` | `api.v1.talent-learning.courses.archive` | `Modules\TalentLearning\Http\Controllers\CourseController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/courses/{id}/publish` | `api.v1.talent-learning.courses.publish` | `Modules\TalentLearning\Http\Controllers\CourseController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/dashboard` | `api.v1.talent-learning.dashboard` | `Modules\TalentLearning\Http\Controllers\DashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/enrolments` | `api.v1.talent-learning.enrolments.index` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/enrolments` | `api.v1.talent-learning.enrolments.store` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/enrolments/{id}` | `api.v1.talent-learning.enrolments.show` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/enrolments/{id}/cancel` | `api.v1.talent-learning.enrolments.cancel` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/enrolments/{id}/complete` | `api.v1.talent-learning.enrolments.complete` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/enrolments/{id}/progress` | `api.v1.talent-learning.enrolments.progress` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@progress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/learning-paths` | `api.v1.talent-learning.learning-paths.index` | `Modules\TalentLearning\Http\Controllers\LearningPathController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/learning-paths` | `api.v1.talent-learning.learning-paths.store` | `Modules\TalentLearning\Http\Controllers\LearningPathController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/learning-paths/{id}` | `api.v1.talent-learning.learning-paths.show` | `Modules\TalentLearning\Http\Controllers\LearningPathController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `PUT` | `/api/v1/talent-learning/learning-paths/{id}` | `api.v1.talent-learning.learning-paths.update` | `Modules\TalentLearning\Http\Controllers\LearningPathController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `DELETE` | `/api/v1/talent-learning/learning-paths/{id}` | `api.v1.talent-learning.learning-paths.destroy` | `Modules\TalentLearning\Http\Controllers\LearningPathController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/learning-paths/{id}/archive` | `api.v1.talent-learning.learning-paths.archive` | `Modules\TalentLearning\Http\Controllers\LearningPathController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/learning-paths/{id}/enrol` | `api.v1.talent-learning.learning-paths.enrol` | `Modules\TalentLearning\Http\Controllers\LearningPathController@enrol` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/learning-paths/{id}/publish` | `api.v1.talent-learning.learning-paths.publish` | `Modules\TalentLearning\Http\Controllers\LearningPathController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/lookups/employees` | `api.v1.talent-learning.lookups.employees` | `Modules\TalentLearning\Http\Controllers\LookupController@employees` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/lookups/positions` | `api.v1.talent-learning.lookups.positions` | `Modules\TalentLearning\Http\Controllers\LookupController@positions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/my/certificates` | `api.v1.talent-learning.my.certificates` | `Modules\TalentLearning\Http\Controllers\CertificateController@mine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/my/enrolments` | `api.v1.talent-learning.my.enrolments` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@mine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/my/enrolments/{id}/progress` | `api.v1.talent-learning.my.enrolments.progress` | `Modules\TalentLearning\Http\Controllers\EnrolmentController@mineProgress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning,read` |
| `GET|HEAD` | `/api/v1/talent-learning/planning/dashboard` | `api.v1.talent-learning.planning.dashboard` | `Modules\TalentLearning\Http\Controllers\PlanningDashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `PUT` | `/api/v1/talent-learning/succession/candidates/{id}` | `api.v1.talent-learning.succession.candidates.update` | `Modules\TalentLearning\Http\Controllers\SuccessorCandidateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `DELETE` | `/api/v1/talent-learning/succession/candidates/{id}` | `api.v1.talent-learning.succession.candidates.destroy` | `Modules\TalentLearning\Http\Controllers\SuccessorCandidateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/succession/positions` | `api.v1.talent-learning.succession.positions.index` | `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/succession/positions` | `api.v1.talent-learning.succession.positions.store` | `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/succession/positions/{id}` | `api.v1.talent-learning.succession.positions.show` | `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `PUT` | `/api/v1/talent-learning/succession/positions/{id}` | `api.v1.talent-learning.succession.positions.update` | `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `DELETE` | `/api/v1/talent-learning/succession/positions/{id}` | `api.v1.talent-learning.succession.positions.destroy` | `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `POST` | `/api/v1/talent-learning/succession/positions/{id}/candidates` | `api.v1.talent-learning.succession.candidates.store` | `Modules\TalentLearning\Http\Controllers\SuccessorCandidateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning` |
| `GET|HEAD` | `/api/v1/talent-learning/surveys` | `api.v1.talent-learning.surveys.index` | `Modules\TalentLearning\Http\Controllers\SurveyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/surveys` | `api.v1.talent-learning.surveys.store` | `Modules\TalentLearning\Http\Controllers\SurveyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `GET|HEAD` | `/api/v1/talent-learning/surveys/{id}` | `api.v1.talent-learning.surveys.show` | `Modules\TalentLearning\Http\Controllers\SurveyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `PUT` | `/api/v1/talent-learning/surveys/{id}` | `api.v1.talent-learning.surveys.update` | `Modules\TalentLearning\Http\Controllers\SurveyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `DELETE` | `/api/v1/talent-learning/surveys/{id}` | `api.v1.talent-learning.surveys.destroy` | `Modules\TalentLearning\Http\Controllers\SurveyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/surveys/{id}/close` | `api.v1.talent-learning.surveys.close` | `Modules\TalentLearning\Http\Controllers\SurveyController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/surveys/{id}/open` | `api.v1.talent-learning.surveys.open` | `Modules\TalentLearning\Http\Controllers\SurveyController@open` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |
| `POST` | `/api/v1/talent-learning/surveys/{id}/responses` | `api.v1.talent-learning.surveys.respond` | `Modules\TalentLearning\Http\Controllers\SurveyController@respond` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning,read` |
| `GET|HEAD` | `/api/v1/talent-learning/surveys/{id}/results` | `api.v1.talent-learning.surveys.results` | `Modules\TalentLearning\Http\Controllers\SurveyController@results` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/talent-learning/certificates`

- **Route Name**: `api.v1.talent-learning.certificates.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\CertificateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `course_id`: `['nullable', 'uuid']`
  - `employee_id`: `['nullable', 'uuid']`
  - `validity`: `['nullable', 'in:valid,expired,expiring']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `enrolment_id`: `$this->enrolment_id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `certificate_number`: `$this->certificate_number`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `is_valid`: `$this->expires_on === null || $this->expires_on->greaterThanOrEqualTo(today())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', LmsCertificate::class`
- **Eager Loading (`with`/`load`)**: `'course'`
- **Service / Action Calls**: `$this->annotator->annotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compensation/cycles`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in([CompCycle::Draft, CompCycle::Open, CompCycle::Closed])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CompCycleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `effective_on`: `$this->effective_on->toDateString()`
  - `status`: `$this->status`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `pools`: `$this->whenLoaded('pools', fn() => BudgetPoolResource::collection($this->pools))`
  - `guidelines`: `$this->whenLoaded('guidelines', fn(): array => $this->guidelines->map(static fn($guideline): array => ['performance_rating' => $guideline->performance_rating, 'min_percent' => $guideline->min_percent, 'max_percent' => $guideline->max_percent])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\BudgetPoolResource`**:
    - `id`: `$this->id`
    - `cycle_id`: `$this->cycle_id`
    - `name`: `$this->name`
    - `department_id`: `$this->department_id`
    - `budget_amount`: `$this->budget_amount`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CompCycle::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/cycles`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\CompCycleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:150'], 'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'], 'currency' => ['required', 'string', 'size:3', 'alpha:ascii'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => array_filter(['required', 'date_format:Y-m-d', $this->filled('starts_on') ? 'after_or_equal:starts_on' : null]), 'effective_on' => ['required', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:5000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CompCycleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `effective_on`: `$this->effective_on->toDateString()`
  - `status`: `$this->status`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `pools`: `$this->whenLoaded('pools', fn() => BudgetPoolResource::collection($this->pools))`
  - `guidelines`: `$this->whenLoaded('guidelines', fn(): array => $this->guidelines->map(static fn($guideline): array => ['performance_rating' => $guideline->performance_rating, 'min_percent' => $guideline->min_percent, 'max_percent' => $guideline->max_percent])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\BudgetPoolResource`**:
    - `id`: `$this->id`
    - `cycle_id`: `$this->cycle_id`
    - `name`: `$this->name`
    - `department_id`: `$this->department_id`
    - `budget_amount`: `$this->budget_amount`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CompCycle::class`
- **Eager Loading (`with`/`load`)**: `['pools', 'guidelines']`
- **Service / Action Calls**: `$this->compensation->createCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compensation/cycles/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CompCycleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `effective_on`: `$this->effective_on->toDateString()`
  - `status`: `$this->status`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `pools`: `$this->whenLoaded('pools', fn() => BudgetPoolResource::collection($this->pools))`
  - `guidelines`: `$this->whenLoaded('guidelines', fn(): array => $this->guidelines->map(static fn($guideline): array => ['performance_rating' => $guideline->performance_rating, 'min_percent' => $guideline->min_percent, 'max_percent' => $guideline->max_percent])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\BudgetPoolResource`**:
    - `id`: `$this->id`
    - `cycle_id`: `$this->cycle_id`
    - `name`: `$this->name`
    - `department_id`: `$this->department_id`
    - `budget_amount`: `$this->budget_amount`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $cycle`
- **Eager Loading (`with`/`load`)**: `['pools', 'guidelines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/compensation/cycles/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\CompCycleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:150'], 'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'], 'currency' => ['required', 'string', 'size:3', 'alpha:ascii'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => array_filter(['required', 'date_format:Y-m-d', $this->filled('starts_on') ? 'after_or_equal:starts_on' : null]), 'effective_on' => ['required', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:5000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CompCycleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `effective_on`: `$this->effective_on->toDateString()`
  - `status`: `$this->status`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `pools`: `$this->whenLoaded('pools', fn() => BudgetPoolResource::collection($this->pools))`
  - `guidelines`: `$this->whenLoaded('guidelines', fn(): array => $this->guidelines->map(static fn($guideline): array => ['performance_rating' => $guideline->performance_rating, 'min_percent' => $guideline->min_percent, 'max_percent' => $guideline->max_percent])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\BudgetPoolResource`**:
    - `id`: `$this->id`
    - `cycle_id`: `$this->cycle_id`
    - `name`: `$this->name`
    - `department_id`: `$this->department_id`
    - `budget_amount`: `$this->budget_amount`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $cycle`
- **Eager Loading (`with`/`load`)**: `['pools', 'guidelines']`
- **Service / Action Calls**: `$this->compensation->updateCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/compensation/cycles/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $cycle`
- **Service / Action Calls**: `$this->compensation->deleteCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/cycles/{id}/close`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.close`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CompCycleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `effective_on`: `$this->effective_on->toDateString()`
  - `status`: `$this->status`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `pools`: `$this->whenLoaded('pools', fn() => BudgetPoolResource::collection($this->pools))`
  - `guidelines`: `$this->whenLoaded('guidelines', fn(): array => $this->guidelines->map(static fn($guideline): array => ['performance_rating' => $guideline->performance_rating, 'min_percent' => $guideline->min_percent, 'max_percent' => $guideline->max_percent])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\BudgetPoolResource`**:
    - `id`: `$this->id`
    - `cycle_id`: `$this->cycle_id`
    - `name`: `$this->name`
    - `department_id`: `$this->department_id`
    - `budget_amount`: `$this->budget_amount`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $cycle`
- **Eager Loading (`with`/`load`)**: `['pools', 'guidelines']`
- **Service / Action Calls**: `$this->compensation->closeCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/compensation/cycles/{id}/guidelines`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.guidelines`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@guidelines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\GuidelinesRequest`
  - **Regole**:
    - `guidelines`: `['required', 'array', 'max:5']`
    - `guidelines.*.performance_rating`: `['required', 'integer', 'between:1,5']`
    - `guidelines.*.min_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `guidelines.*.max_percent`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CompCycleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `effective_on`: `$this->effective_on->toDateString()`
  - `status`: `$this->status`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `pools`: `$this->whenLoaded('pools', fn() => BudgetPoolResource::collection($this->pools))`
  - `guidelines`: `$this->whenLoaded('guidelines', fn(): array => $this->guidelines->map(static fn($guideline): array => ['performance_rating' => $guideline->performance_rating, 'min_percent' => $guideline->min_percent, 'max_percent' => $guideline->max_percent])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\BudgetPoolResource`**:
    - `id`: `$this->id`
    - `cycle_id`: `$this->cycle_id`
    - `name`: `$this->name`
    - `department_id`: `$this->department_id`
    - `budget_amount`: `$this->budget_amount`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $cycle`
- **Eager Loading (`with`/`load`)**: `['pools', 'guidelines']`
- **Service / Action Calls**: `$this->compensation->replaceGuidelines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/cycles/{id}/open`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.open`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@open`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CompCycleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `fiscal_year`: `$this->fiscal_year`
  - `currency`: `$this->currency`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `effective_on`: `$this->effective_on->toDateString()`
  - `status`: `$this->status`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `pools`: `$this->whenLoaded('pools', fn() => BudgetPoolResource::collection($this->pools))`
  - `guidelines`: `$this->whenLoaded('guidelines', fn(): array => $this->guidelines->map(static fn($guideline): array => ['performance_rating' => $guideline->performance_rating, 'min_percent' => $guideline->min_percent, 'max_percent' => $guideline->max_percent])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\BudgetPoolResource`**:
    - `id`: `$this->id`
    - `cycle_id`: `$this->cycle_id`
    - `name`: `$this->name`
    - `department_id`: `$this->department_id`
    - `budget_amount`: `$this->budget_amount`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $cycle`
- **Eager Loading (`with`/`load`)**: `['pools', 'guidelines']`
- **Service / Action Calls**: `$this->compensation->openCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compensation/cycles/{id}/summary`

- **Route Name**: `api.v1.talent-learning.compensation.cycles.summary`
- **Action**: `Modules\TalentLearning\Http\Controllers\CompCycleController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->compensation->summary($cycle)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $cycle`
- **Service / Action Calls**: `$this->compensation->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compensation/pools`

- **Route Name**: `api.v1.talent-learning.compensation.pools.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\BudgetPoolController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `cycle_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\BudgetPoolResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `name`: `$this->name`
  - `department_id`: `$this->department_id`
  - `budget_amount`: `$this->budget_amount`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CompBudgetPool::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/pools`

- **Route Name**: `api.v1.talent-learning.compensation.pools.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\BudgetPoolController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\BudgetPoolRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:150'], 'department_id' => ['nullable', 'uuid'], 'budget_amount' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['cycle_id' => ['required', 'uuid', $this->ownRow('tl_comp_cycles')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\BudgetPoolResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `name`: `$this->name`
  - `department_id`: `$this->department_id`
  - `budget_amount`: `$this->budget_amount`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CompBudgetPool::class`
- **Service / Action Calls**: `$this->compensation->createPool()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compensation/pools/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.pools.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\BudgetPoolController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\BudgetPoolResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `name`: `$this->name`
  - `department_id`: `$this->department_id`
  - `budget_amount`: `$this->budget_amount`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $pool`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/compensation/pools/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.pools.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\BudgetPoolController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\BudgetPoolRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:150'], 'department_id' => ['nullable', 'uuid'], 'budget_amount' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['cycle_id' => ['required', 'uuid', $this->ownRow('tl_comp_cycles')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\BudgetPoolResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `name`: `$this->name`
  - `department_id`: `$this->department_id`
  - `budget_amount`: `$this->budget_amount`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $pool`
- **Service / Action Calls**: `$this->compensation->updatePool()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/compensation/pools/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.pools.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\BudgetPoolController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $pool`
- **Service / Action Calls**: `$this->compensation->deletePool()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compensation/proposals`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `cycle_id`: `['nullable', 'uuid']`
  - `budget_pool_id`: `['nullable', 'uuid']`
  - `employee_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in([CompProposal::Draft, CompProposal::Submitted, CompProposal::Approved, CompProposal::Rejected])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\MeritProposalResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `budget_pool_id`: `$this->budget_pool_id`
  - `pool`: `$this->whenLoaded('pool', fn(): array => ['id' => $this->pool->id, 'name' => $this->pool->name])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `performance_rating`: `$this->performance_rating`
  - `current_salary`: `$this->current_salary`
  - `increase_percent`: `$this->increase_percent`
  - `increase_amount`: `$this->increase_amount`
  - `new_salary`: `$this->new_salary`
  - `is_exception`: `$this->is_exception`
  - `justification`: `$this->justification`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by_user_id`: `$this->decided_by_user_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CompProposal::class`
- **Eager Loading (`with`/`load`)**: `'pool:id,name'`
- **Service / Action Calls**: `$this->annotator->annotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/proposals`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\MeritProposalRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['budget_pool_id' => ['required', 'uuid', $this->ownRow('tl_comp_budget_pools')], 'performance_rating' => ['required', 'integer', 'between:1,5'], 'increase_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'justification' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['cycle_id' => ['required', 'uuid', $this->ownRow('tl_comp_cycles')], 'employee_id' => ['required', 'uuid'], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\MeritProposalResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `budget_pool_id`: `$this->budget_pool_id`
  - `pool`: `$this->whenLoaded('pool', fn(): array => ['id' => $this->pool->id, 'name' => $this->pool->name])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `performance_rating`: `$this->performance_rating`
  - `current_salary`: `$this->current_salary`
  - `increase_percent`: `$this->increase_percent`
  - `increase_amount`: `$this->increase_amount`
  - `new_salary`: `$this->new_salary`
  - `is_exception`: `$this->is_exception`
  - `justification`: `$this->justification`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by_user_id`: `$this->decided_by_user_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CompProposal::class`
- **Service / Action Calls**: `$this->compensation->createProposal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compensation/proposals/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\MeritProposalResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `budget_pool_id`: `$this->budget_pool_id`
  - `pool`: `$this->whenLoaded('pool', fn(): array => ['id' => $this->pool->id, 'name' => $this->pool->name])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `performance_rating`: `$this->performance_rating`
  - `current_salary`: `$this->current_salary`
  - `increase_percent`: `$this->increase_percent`
  - `increase_amount`: `$this->increase_amount`
  - `new_salary`: `$this->new_salary`
  - `is_exception`: `$this->is_exception`
  - `justification`: `$this->justification`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by_user_id`: `$this->decided_by_user_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $proposal`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/compensation/proposals/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\MeritProposalRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['budget_pool_id' => ['required', 'uuid', $this->ownRow('tl_comp_budget_pools')], 'performance_rating' => ['required', 'integer', 'between:1,5'], 'increase_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'justification' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['cycle_id' => ['required', 'uuid', $this->ownRow('tl_comp_cycles')], 'employee_id' => ['required', 'uuid'], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\MeritProposalResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `budget_pool_id`: `$this->budget_pool_id`
  - `pool`: `$this->whenLoaded('pool', fn(): array => ['id' => $this->pool->id, 'name' => $this->pool->name])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `performance_rating`: `$this->performance_rating`
  - `current_salary`: `$this->current_salary`
  - `increase_percent`: `$this->increase_percent`
  - `increase_amount`: `$this->increase_amount`
  - `new_salary`: `$this->new_salary`
  - `is_exception`: `$this->is_exception`
  - `justification`: `$this->justification`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by_user_id`: `$this->decided_by_user_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $proposal`
- **Service / Action Calls**: `$this->compensation->updateProposal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/compensation/proposals/{id}`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $proposal`
- **Service / Action Calls**: `$this->compensation->deleteProposal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/proposals/{id}/approve`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.approve`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\DecisionRequest`
  - **Regole**:
    - `decision_note`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\MeritProposalResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `budget_pool_id`: `$this->budget_pool_id`
  - `pool`: `$this->whenLoaded('pool', fn(): array => ['id' => $this->pool->id, 'name' => $this->pool->name])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `performance_rating`: `$this->performance_rating`
  - `current_salary`: `$this->current_salary`
  - `increase_percent`: `$this->increase_percent`
  - `increase_amount`: `$this->increase_amount`
  - `new_salary`: `$this->new_salary`
  - `is_exception`: `$this->is_exception`
  - `justification`: `$this->justification`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by_user_id`: `$this->decided_by_user_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $proposal`
- **Service / Action Calls**: `$this->compensation->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/proposals/{id}/reject`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.reject`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\DecisionRequest`
  - **Regole**:
    - `decision_note`: `[$this->routeIs('*.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\MeritProposalResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `budget_pool_id`: `$this->budget_pool_id`
  - `pool`: `$this->whenLoaded('pool', fn(): array => ['id' => $this->pool->id, 'name' => $this->pool->name])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `performance_rating`: `$this->performance_rating`
  - `current_salary`: `$this->current_salary`
  - `increase_percent`: `$this->increase_percent`
  - `increase_amount`: `$this->increase_amount`
  - `new_salary`: `$this->new_salary`
  - `is_exception`: `$this->is_exception`
  - `justification`: `$this->justification`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by_user_id`: `$this->decided_by_user_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $proposal`
- **Service / Action Calls**: `$this->compensation->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/compensation/proposals/{id}/submit`

- **Route Name**: `api.v1.talent-learning.compensation.proposals.submit`
- **Action**: `Modules\TalentLearning\Http\Controllers\MeritProposalController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\MeritProposalResource`
  - `id`: `$this->id`
  - `cycle_id`: `$this->cycle_id`
  - `budget_pool_id`: `$this->budget_pool_id`
  - `pool`: `$this->whenLoaded('pool', fn(): array => ['id' => $this->pool->id, 'name' => $this->pool->name])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `performance_rating`: `$this->performance_rating`
  - `current_salary`: `$this->current_salary`
  - `increase_percent`: `$this->increase_percent`
  - `increase_amount`: `$this->increase_amount`
  - `new_salary`: `$this->new_salary`
  - `is_exception`: `$this->is_exception`
  - `justification`: `$this->justification`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `decided_by_user_id`: `$this->decided_by_user_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $proposal`
- **Service / Action Calls**: `$this->compensation->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/compliance`

- **Route Name**: `api.v1.talent-learning.compliance`
- **Action**: `Modules\TalentLearning\Http\Controllers\ComplianceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `course_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->learning->compliance($this->tenantId(), $filters['course_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', LmsCourse::class`
- **Service / Action Calls**: `$this->learning->compliance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/courses`

- **Route Name**: `api.v1.talent-learning.courses.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\CourseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in([LmsCourse::Draft, LmsCourse::Published, LmsCourse::Archived])]`
  - `delivery`: `['nullable', Rule::in(LmsCourse::Deliveries)]`
  - `is_mandatory`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `delivery`: `$this->delivery`
  - `duration_hours`: `$this->duration_hours`
  - `is_mandatory`: `$this->is_mandatory`
  - `validity_months`: `$this->validity_months`
  - `pass_score`: `$this->pass_score`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LmsCourse::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/courses`

- **Route Name**: `api.v1.talent-learning.courses.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\CourseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\CourseRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'title' => ['required', 'string', 'max:200'], 'description' => ['nullable', 'string', 'max:10000'], 'delivery' => ['required', Rule::in(LmsCourse::Deliveries)], 'duration_hours' => ['required', 'numeric', 'min:0', 'max:9999'], 'is_mandatory' => ['boolean'], 'validity_months' => ['nullable', 'integer', 'min:1', 'max:240'], 'pass_score' => ['nullable', 'integer', 'min:1', 'max:100']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `delivery`: `$this->delivery`
  - `duration_hours`: `$this->duration_hours`
  - `is_mandatory`: `$this->is_mandatory`
  - `validity_months`: `$this->validity_months`
  - `pass_score`: `$this->pass_score`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LmsCourse::class`
- **Service / Action Calls**: `$this->learning->createCourse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/courses/{id}`

- **Route Name**: `api.v1.talent-learning.courses.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\CourseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `delivery`: `$this->delivery`
  - `duration_hours`: `$this->duration_hours`
  - `is_mandatory`: `$this->is_mandatory`
  - `validity_months`: `$this->validity_months`
  - `pass_score`: `$this->pass_score`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $course`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/courses/{id}`

- **Route Name**: `api.v1.talent-learning.courses.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\CourseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\CourseRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'title' => ['required', 'string', 'max:200'], 'description' => ['nullable', 'string', 'max:10000'], 'delivery' => ['required', Rule::in(LmsCourse::Deliveries)], 'duration_hours' => ['required', 'numeric', 'min:0', 'max:9999'], 'is_mandatory' => ['boolean'], 'validity_months' => ['nullable', 'integer', 'min:1', 'max:240'], 'pass_score' => ['nullable', 'integer', 'min:1', 'max:100']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `delivery`: `$this->delivery`
  - `duration_hours`: `$this->duration_hours`
  - `is_mandatory`: `$this->is_mandatory`
  - `validity_months`: `$this->validity_months`
  - `pass_score`: `$this->pass_score`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Service / Action Calls**: `$this->learning->updateCourse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/courses/{id}`

- **Route Name**: `api.v1.talent-learning.courses.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\CourseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $course`
- **Service / Action Calls**: `$this->learning->deleteCourse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/courses/{id}/archive`

- **Route Name**: `api.v1.talent-learning.courses.archive`
- **Action**: `Modules\TalentLearning\Http\Controllers\CourseController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `delivery`: `$this->delivery`
  - `duration_hours`: `$this->duration_hours`
  - `is_mandatory`: `$this->is_mandatory`
  - `validity_months`: `$this->validity_months`
  - `pass_score`: `$this->pass_score`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Service / Action Calls**: `$this->learning->transitionCourse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/courses/{id}/publish`

- **Route Name**: `api.v1.talent-learning.courses.publish`
- **Action**: `Modules\TalentLearning\Http\Controllers\CourseController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `delivery`: `$this->delivery`
  - `duration_hours`: `$this->duration_hours`
  - `is_mandatory`: `$this->is_mandatory`
  - `validity_months`: `$this->validity_months`
  - `pass_score`: `$this->pass_score`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Service / Action Calls**: `$this->learning->transitionCourse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/dashboard`

- **Route Name**: `api.v1.talent-learning.dashboard`
- **Action**: `Modules\TalentLearning\Http\Controllers\DashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['learning' => $this->learning->summary($tenantId), 'engagement' => $engagement, 'surveys_open' => EngagementSurvey::query()->where('tenant_id', $tenantId)->where('status', EngagementSurvey::Open)->count()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', LmsCourse::class`
- **Service / Action Calls**: `$this->surveys->results()`, `$this->surveys->enps()`, `$this->learning->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($latest !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/enrolments`

- **Route Name**: `api.v1.talent-learning.enrolments.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `course_id`: `['nullable', 'uuid']`
  - `employee_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in([LmsEnrolment::Enrolled, LmsEnrolment::InProgress, LmsEnrolment::Completed, LmsEnrolment::Cancelled])]`
  - `overdue`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', LmsEnrolment::class`
- **Eager Loading (`with`/`load`)**: `['course', 'certificate']`
- **Service / Action Calls**: `$this->annotator->annotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/enrolments`

- **Route Name**: `api.v1.talent-learning.enrolments.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\EnrolmentRequest`
  - **Regole**:
    - `course_id`: `['required', 'uuid', $this->ownRow('tl_courses')]`
    - `employee_id`: `['required', 'uuid']`
    - `due_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LmsEnrolment::class`
- **Service / Action Calls**: `$this->learning->enrol()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/enrolments/{id}`

- **Route Name**: `api.v1.talent-learning.enrolments.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', LmsEnrolment::class`; `'view', $enrolment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/enrolments/{id}/cancel`

- **Route Name**: `api.v1.talent-learning.enrolments.cancel`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $enrolment`
- **Service / Action Calls**: `$this->learning->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/enrolments/{id}/complete`

- **Route Name**: `api.v1.talent-learning.enrolments.complete`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\CompleteEnrolmentRequest`
  - **Regole**:
    - `score`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $enrolment`
- **Service / Action Calls**: `$this->learning->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/enrolments/{id}/progress`

- **Route Name**: `api.v1.talent-learning.enrolments.progress`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@progress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\ProgressRequest`
  - **Regole**:
    - `progress_percent`: `['required', 'integer', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $enrolment`
- **Service / Action Calls**: `$this->learning->recordProgress()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/learning-paths`

- **Route Name**: `api.v1.talent-learning.learning-paths.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in([LmsCourse::Draft, LmsCourse::Published, LmsCourse::Archived])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\LearningPathResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `courses`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'course' => $step->course === null ? null : ['id' => $step->course->id, 'code' => $step->course->code, 'title' => $step->course->title, 'duration_hours' => $step->course->duration_hours, 'status' => $step->course->status]])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LmsLearningPath::class`
- **Eager Loading (`with`/`load`)**: `'steps.course'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/learning-paths`

- **Route Name**: `api.v1.talent-learning.learning-paths.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\LearningPathRequest`
  - **Regole**:
    - `course_ids`: `[$this->isMethod('PUT') ? 'sometimes' : 'required', 'array', 'max:50']`
    - `course_ids.*`: `['uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\LearningPathResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `courses`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'course' => $step->course === null ? null : ['id' => $step->course->id, 'code' => $step->course->code, 'title' => $step->course->title, 'duration_hours' => $step->course->duration_hours, 'status' => $step->course->status]])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LmsLearningPath::class`
- **Eager Loading (`with`/`load`)**: `'steps.course'`
- **Service / Action Calls**: `$this->learning->savePath()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/learning-paths/{id}`

- **Route Name**: `api.v1.talent-learning.learning-paths.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\LearningPathResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `courses`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'course' => $step->course === null ? null : ['id' => $step->course->id, 'code' => $step->course->code, 'title' => $step->course->title, 'duration_hours' => $step->course->duration_hours, 'status' => $step->course->status]])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $path`
- **Eager Loading (`with`/`load`)**: `'steps.course'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/learning-paths/{id}`

- **Route Name**: `api.v1.talent-learning.learning-paths.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\LearningPathRequest`
  - **Regole**:
    - `course_ids`: `[$this->isMethod('PUT') ? 'sometimes' : 'required', 'array', 'max:50']`
    - `course_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\LearningPathResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `courses`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'course' => $step->course === null ? null : ['id' => $step->course->id, 'code' => $step->course->code, 'title' => $step->course->title, 'duration_hours' => $step->course->duration_hours, 'status' => $step->course->status]])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $path`
- **Eager Loading (`with`/`load`)**: `'steps.course'`
- **Service / Action Calls**: `$this->learning->savePath()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/learning-paths/{id}`

- **Route Name**: `api.v1.talent-learning.learning-paths.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $path`
- **Service / Action Calls**: `$this->learning->deletePath()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/learning-paths/{id}/archive`

- **Route Name**: `api.v1.talent-learning.learning-paths.archive`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\LearningPathResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `courses`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'course' => $step->course === null ? null : ['id' => $step->course->id, 'code' => $step->course->code, 'title' => $step->course->title, 'duration_hours' => $step->course->duration_hours, 'status' => $step->course->status]])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $path`
- **Eager Loading (`with`/`load`)**: `'steps.course'`
- **Service / Action Calls**: `$this->learning->transitionPath()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/learning-paths/{id}/enrol`

- **Route Name**: `api.v1.talent-learning.learning-paths.enrol`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@enrol`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\PathEnrolmentRequest`
  - **Regole**:
    - `employee_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `employee_ids.*`: `['uuid', 'distinct']`
    - `due_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $path`; `'create', LmsEnrolment::class`
- **Service / Action Calls**: `$this->learning->enrolInPath()`, `$this->annotator->annotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/learning-paths/{id}/publish`

- **Route Name**: `api.v1.talent-learning.learning-paths.publish`
- **Action**: `Modules\TalentLearning\Http\Controllers\LearningPathController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\LearningPathResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `courses`: `$this->whenLoaded('steps', fn(): array => $this->steps->map(static fn($step): array => ['position' => $step->position, 'course' => $step->course === null ? null : ['id' => $step->course->id, 'code' => $step->course->code, 'title' => $step->course->title, 'duration_hours' => $step->course->duration_hours, 'status' => $step->course->status]])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $path`
- **Eager Loading (`with`/`load`)**: `'steps.course'`
- **Service / Action Calls**: `$this->learning->transitionPath()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/lookups/employees`

- **Route Name**: `api.v1.talent-learning.lookups.employees`
- **Action**: `Modules\TalentLearning\Http\Controllers\LookupController@employees`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `search`: `['nullable', 'string', 'max:100']`
  - `limit`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => array_map(static fn($employee): array => $employee->toArray(), $this->directory->activeEmployees($this->tenantId(), $filters['search'] ?? null, (int) ($filters['limit'] ?? 25)))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'lookup', LmsCourse::class`
- **Service / Action Calls**: `$this->directory->activeEmployees()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/lookups/positions`

- **Route Name**: `api.v1.talent-learning.lookups.positions`
- **Action**: `Modules\TalentLearning\Http\Controllers\LookupController@positions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `search`: `['nullable', 'string', 'max:100']`
  - `limit`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => array_map(static fn($position): array => $position->toArray(), $this->directory->positions($this->tenantId(), $filters['search'] ?? null, (int) ($filters['limit'] ?? 25)))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'lookup', LmsCourse::class`
- **Service / Action Calls**: `$this->directory->positions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/my/certificates`

- **Route Name**: `api.v1.talent-learning.my.certificates`
- **Action**: `Modules\TalentLearning\Http\Controllers\CertificateController@mine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `enrolment_id`: `$this->enrolment_id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `certificate_number`: `$this->certificate_number`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `is_valid`: `$this->expires_on === null || $this->expires_on->greaterThanOrEqualTo(today())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'course'`
- **Service / Action Calls**: `$this->directory->employeeOfUser()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/my/enrolments`

- **Route Name**: `api.v1.talent-learning.my.enrolments`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@mine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['course', 'certificate']`
- **Service / Action Calls**: `$this->directory->employeeOfUser()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/my/enrolments/{id}/progress`

- **Route Name**: `api.v1.talent-learning.my.enrolments.progress`
- **Action**: `Modules\TalentLearning\Http\Controllers\EnrolmentController@mineProgress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\ProgressRequest`
  - **Regole**:
    - `progress_percent`: `['required', 'integer', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\EnrolmentResource`
  - `id`: `$this->id`
  - `course_id`: `$this->course_id`
  - `course`: `$this->whenLoaded('course', fn(): array => ['id' => $this->course->id, 'code' => $this->course->code, 'title' => $this->course->title, 'is_mandatory' => $this->course->is_mandatory, 'pass_score' => $this->course->pass_score])`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `learning_path_id`: `$this->learning_path_id`
  - `status`: `$this->status`
  - `progress_percent`: `$this->progress_percent`
  - `due_on`: `$this->due_on?->toDateString()`
  - `is_overdue`: `in_array($this->status, [LmsEnrolment::Enrolled, LmsEnrolment::InProgress], true) && $this->due_on !== null && $this->due_on->isBefore(today())`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `score`: `$this->score`
  - `certificate`: `$this->whenLoaded('certificate', fn(): ?array => $this->certificate === null ? null : ['id' => $this->certificate->id, 'certificate_number' => $this->certificate->certificate_number, 'expires_on' => $this->certificate->expires_on?->toDateString()])`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->directory->employeeOfUser()`, `$this->learning->recordProgress()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/planning/dashboard`

- **Route Name**: `api.v1.talent-learning.planning.dashboard`
- **Action**: `Modules\TalentLearning\Http\Controllers\PlanningDashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['succession' => $this->succession->summary($this->tenantId()), 'compensation' => $this->compensation->overview($this->tenantId())]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SuccessionPosition::class`
- **Service / Action Calls**: `$this->succession->summary()`, `$this->compensation->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/succession/candidates/{id}`

- **Route Name**: `api.v1.talent-learning.succession.candidates.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessorCandidateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\SuccessorCandidateRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['readiness' => ['string', Rule::in(SuccessionCandidate::Readiness)], 'risk_of_loss' => ['string', Rule::in(SuccessionCandidate::Levels)], 'potential' => ['string', Rule::in(SuccessionCandidate::Levels)], 'ranking' => ['integer', 'min:1', 'max:999'], 'development_plan' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['employee_id' => ['required', 'uuid'], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SuccessorCandidateResource`
  - `id`: `$this->id`
  - `succession_position_id`: `$this->succession_position_id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `readiness`: `$this->readiness`
  - `risk_of_loss`: `$this->risk_of_loss`
  - `potential`: `$this->potential`
  - `ranking`: `$this->ranking`
  - `development_plan`: `$this->development_plan`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $candidate`
- **Service / Action Calls**: `$this->succession->updateCandidate()`, `$this->annotator->annotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/succession/candidates/{id}`

- **Route Name**: `api.v1.talent-learning.succession.candidates.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessorCandidateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $candidate`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/succession/positions`

- **Route Name**: `api.v1.talent-learning.succession.positions.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in([SuccessionPosition::Active, SuccessionPosition::Archived])]`
  - `criticality`: `['nullable', Rule::in(SuccessionPosition::Criticality)]`
  - `coverage`: `['nullable', Rule::in([SuccessionService::Covered, SuccessionService::AtRisk, SuccessionService::Uncovered])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SuccessionPositionResource`
  - `id`: `$this->id`
  - `position_id`: `$this->position_id`
  - `title`: `$this->title`
  - `incumbent_employee_id`: `$this->incumbent_employee_id`
  - `incumbent`: `$this->whenLoaded('incumbent')`
  - `criticality`: `$this->criticality`
  - `vacancy_risk`: `$this->vacancy_risk`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `coverage`: `$this->whenLoaded('candidates', fn(): string => app(SuccessionService::class)->coverage($this->candidates))`
  - `candidates`: `$this->whenLoaded('candidates', fn() => SuccessorCandidateResource::collection($this->candidates))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\SuccessorCandidateResource`**:
    - `id`: `$this->id`
    - `succession_position_id`: `$this->succession_position_id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee')`
    - `readiness`: `$this->readiness`
    - `risk_of_loss`: `$this->risk_of_loss`
    - `potential`: `$this->potential`
    - `ranking`: `$this->ranking`
    - `development_plan`: `$this->development_plan`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SuccessionPosition::class`
- **Eager Loading (`with`/`load`)**: `'candidates'`
- **Service / Action Calls**: `$this->succession->coverage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/succession/positions`

- **Route Name**: `api.v1.talent-learning.succession.positions.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\SuccessionPositionRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['position_id' => ['nullable', 'uuid'], 'title' => ['nullable', 'string', 'max:150'], 'incumbent_employee_id' => ['nullable', 'uuid'], 'criticality' => ['string', Rule::in(SuccessionPosition::Criticality)], 'vacancy_risk' => ['string', Rule::in(SuccessionPosition::VacancyRisks)], 'status' => ['string', Rule::in([SuccessionPosition::Active, SuccessionPosition::Archived])], 'notes' => ['nullable', 'string', 'max:5000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SuccessionPositionResource`
  - `id`: `$this->id`
  - `position_id`: `$this->position_id`
  - `title`: `$this->title`
  - `incumbent_employee_id`: `$this->incumbent_employee_id`
  - `incumbent`: `$this->whenLoaded('incumbent')`
  - `criticality`: `$this->criticality`
  - `vacancy_risk`: `$this->vacancy_risk`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `coverage`: `$this->whenLoaded('candidates', fn(): string => app(SuccessionService::class)->coverage($this->candidates))`
  - `candidates`: `$this->whenLoaded('candidates', fn() => SuccessorCandidateResource::collection($this->candidates))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\SuccessorCandidateResource`**:
    - `id`: `$this->id`
    - `succession_position_id`: `$this->succession_position_id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee')`
    - `readiness`: `$this->readiness`
    - `risk_of_loss`: `$this->risk_of_loss`
    - `potential`: `$this->potential`
    - `ranking`: `$this->ranking`
    - `development_plan`: `$this->development_plan`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SuccessionPosition::class`
- **Eager Loading (`with`/`load`)**: `'candidates'`
- **Service / Action Calls**: `$this->succession->createPosition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/succession/positions/{id}`

- **Route Name**: `api.v1.talent-learning.succession.positions.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SuccessionPositionResource`
  - `id`: `$this->id`
  - `position_id`: `$this->position_id`
  - `title`: `$this->title`
  - `incumbent_employee_id`: `$this->incumbent_employee_id`
  - `incumbent`: `$this->whenLoaded('incumbent')`
  - `criticality`: `$this->criticality`
  - `vacancy_risk`: `$this->vacancy_risk`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `coverage`: `$this->whenLoaded('candidates', fn(): string => app(SuccessionService::class)->coverage($this->candidates))`
  - `candidates`: `$this->whenLoaded('candidates', fn() => SuccessorCandidateResource::collection($this->candidates))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\SuccessorCandidateResource`**:
    - `id`: `$this->id`
    - `succession_position_id`: `$this->succession_position_id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee')`
    - `readiness`: `$this->readiness`
    - `risk_of_loss`: `$this->risk_of_loss`
    - `potential`: `$this->potential`
    - `ranking`: `$this->ranking`
    - `development_plan`: `$this->development_plan`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $position`
- **Eager Loading (`with`/`load`)**: `'candidates'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/succession/positions/{id}`

- **Route Name**: `api.v1.talent-learning.succession.positions.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\SuccessionPositionRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['position_id' => ['nullable', 'uuid'], 'title' => ['nullable', 'string', 'max:150'], 'incumbent_employee_id' => ['nullable', 'uuid'], 'criticality' => ['string', Rule::in(SuccessionPosition::Criticality)], 'vacancy_risk' => ['string', Rule::in(SuccessionPosition::VacancyRisks)], 'status' => ['string', Rule::in([SuccessionPosition::Active, SuccessionPosition::Archived])], 'notes' => ['nullable', 'string', 'max:5000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SuccessionPositionResource`
  - `id`: `$this->id`
  - `position_id`: `$this->position_id`
  - `title`: `$this->title`
  - `incumbent_employee_id`: `$this->incumbent_employee_id`
  - `incumbent`: `$this->whenLoaded('incumbent')`
  - `criticality`: `$this->criticality`
  - `vacancy_risk`: `$this->vacancy_risk`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `coverage`: `$this->whenLoaded('candidates', fn(): string => app(SuccessionService::class)->coverage($this->candidates))`
  - `candidates`: `$this->whenLoaded('candidates', fn() => SuccessorCandidateResource::collection($this->candidates))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\TalentLearning\Http\Resources\SuccessorCandidateResource`**:
    - `id`: `$this->id`
    - `succession_position_id`: `$this->succession_position_id`
    - `employee_id`: `$this->employee_id`
    - `employee`: `$this->whenLoaded('employee')`
    - `readiness`: `$this->readiness`
    - `risk_of_loss`: `$this->risk_of_loss`
    - `potential`: `$this->potential`
    - `ranking`: `$this->ranking`
    - `development_plan`: `$this->development_plan`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $position`
- **Eager Loading (`with`/`load`)**: `'candidates'`
- **Service / Action Calls**: `$this->succession->updatePosition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/succession/positions/{id}`

- **Route Name**: `api.v1.talent-learning.succession.positions.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessionPositionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $position`
- **Service / Action Calls**: `$this->succession->deletePosition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/succession/positions/{id}/candidates`

- **Route Name**: `api.v1.talent-learning.succession.candidates.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\SuccessorCandidateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\SuccessorCandidateRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['readiness' => ['string', Rule::in(SuccessionCandidate::Readiness)], 'risk_of_loss' => ['string', Rule::in(SuccessionCandidate::Levels)], 'potential' => ['string', Rule::in(SuccessionCandidate::Levels)], 'ranking' => ['integer', 'min:1', 'max:999'], 'development_plan' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['employee_id' => ['required', 'uuid'], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SuccessorCandidateResource`
  - `id`: `$this->id`
  - `succession_position_id`: `$this->succession_position_id`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('employee')`
  - `readiness`: `$this->readiness`
  - `risk_of_loss`: `$this->risk_of_loss`
  - `potential`: `$this->potential`
  - `ranking`: `$this->ranking`
  - `development_plan`: `$this->development_plan`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $position`
- **Service / Action Calls**: `$this->succession->addCandidate()`, `$this->annotator->annotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/surveys`

- **Route Name**: `api.v1.talent-learning.surveys.index`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in([EngagementSurvey::Draft, EngagementSurvey::Open, EngagementSurvey::Closed])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SurveyResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_anonymous`: `$this->is_anonymous`
  - `min_group_size`: `$this->min_group_size`
  - `opens_on`: `$this->opens_on?->toDateString()`
  - `closes_on`: `$this->closes_on?->toDateString()`
  - `has_answered`: `$this->when(isset($this->resource->has_answered), fn(): bool => (bool) $this->resource->has_answered)`
  - `questions`: `$this->whenLoaded('questions', fn(): array => $this->questions->map(static fn($question): array => ['id' => $question->id, 'position' => $question->position, 'prompt' => $question->prompt, 'question_type' => $question->question_type, 'is_required' => $question->is_required])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EngagementSurvey::class`
- **Service / Action Calls**: `$this->surveys->hasAnswered()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/surveys`

- **Route Name**: `api.v1.talent-learning.surveys.store`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\SurveyRequest`
  - **Regole**:
    - `questions`: `[$this->isMethod('PUT') ? 'sometimes' : 'required', 'array', 'min:1', 'max:60']`
    - `questions.*.prompt`: `['required', 'string', 'max:1000']`
    - `questions.*.question_type`: `['required', Rule::in([EngagementQuestion::Rating, EngagementQuestion::Enps, EngagementQuestion::Text])]`
    - `questions.*.is_required`: `['boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SurveyResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_anonymous`: `$this->is_anonymous`
  - `min_group_size`: `$this->min_group_size`
  - `opens_on`: `$this->opens_on?->toDateString()`
  - `closes_on`: `$this->closes_on?->toDateString()`
  - `has_answered`: `$this->when(isset($this->resource->has_answered), fn(): bool => (bool) $this->resource->has_answered)`
  - `questions`: `$this->whenLoaded('questions', fn(): array => $this->questions->map(static fn($question): array => ['id' => $question->id, 'position' => $question->position, 'prompt' => $question->prompt, 'question_type' => $question->question_type, 'is_required' => $question->is_required])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EngagementSurvey::class`
- **Eager Loading (`with`/`load`)**: `'questions'`
- **Service / Action Calls**: `$this->surveys->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/surveys/{id}`

- **Route Name**: `api.v1.talent-learning.surveys.show`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SurveyResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_anonymous`: `$this->is_anonymous`
  - `min_group_size`: `$this->min_group_size`
  - `opens_on`: `$this->opens_on?->toDateString()`
  - `closes_on`: `$this->closes_on?->toDateString()`
  - `has_answered`: `$this->when(isset($this->resource->has_answered), fn(): bool => (bool) $this->resource->has_answered)`
  - `questions`: `$this->whenLoaded('questions', fn(): array => $this->questions->map(static fn($question): array => ['id' => $question->id, 'position' => $question->position, 'prompt' => $question->prompt, 'question_type' => $question->question_type, 'is_required' => $question->is_required])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $survey`
- **Eager Loading (`with`/`load`)**: `'questions'`
- **Service / Action Calls**: `$this->surveys->hasAnswered()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/talent-learning/surveys/{id}`

- **Route Name**: `api.v1.talent-learning.surveys.update`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\SurveyRequest`
  - **Regole**:
    - `questions`: `[$this->isMethod('PUT') ? 'sometimes' : 'required', 'array', 'min:1', 'max:60']`
    - `questions.*.prompt`: `['required', 'string', 'max:1000']`
    - `questions.*.question_type`: `['required', Rule::in([EngagementQuestion::Rating, EngagementQuestion::Enps, EngagementQuestion::Text])]`
    - `questions.*.is_required`: `['boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SurveyResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_anonymous`: `$this->is_anonymous`
  - `min_group_size`: `$this->min_group_size`
  - `opens_on`: `$this->opens_on?->toDateString()`
  - `closes_on`: `$this->closes_on?->toDateString()`
  - `has_answered`: `$this->when(isset($this->resource->has_answered), fn(): bool => (bool) $this->resource->has_answered)`
  - `questions`: `$this->whenLoaded('questions', fn(): array => $this->questions->map(static fn($question): array => ['id' => $question->id, 'position' => $question->position, 'prompt' => $question->prompt, 'question_type' => $question->question_type, 'is_required' => $question->is_required])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $survey`
- **Eager Loading (`with`/`load`)**: `'questions'`
- **Service / Action Calls**: `$this->surveys->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/talent-learning/surveys/{id}`

- **Route Name**: `api.v1.talent-learning.surveys.destroy`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $survey`
- **Service / Action Calls**: `$this->surveys->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/surveys/{id}/close`

- **Route Name**: `api.v1.talent-learning.surveys.close`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SurveyResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_anonymous`: `$this->is_anonymous`
  - `min_group_size`: `$this->min_group_size`
  - `opens_on`: `$this->opens_on?->toDateString()`
  - `closes_on`: `$this->closes_on?->toDateString()`
  - `has_answered`: `$this->when(isset($this->resource->has_answered), fn(): bool => (bool) $this->resource->has_answered)`
  - `questions`: `$this->whenLoaded('questions', fn(): array => $this->questions->map(static fn($question): array => ['id' => $question->id, 'position' => $question->position, 'prompt' => $question->prompt, 'question_type' => $question->question_type, 'is_required' => $question->is_required])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $survey`
- **Eager Loading (`with`/`load`)**: `'questions'`
- **Service / Action Calls**: `$this->surveys->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/surveys/{id}/open`

- **Route Name**: `api.v1.talent-learning.surveys.open`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@open`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TalentLearning\Http\Resources\SurveyResource`
  - `id`: `$this->id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `is_anonymous`: `$this->is_anonymous`
  - `min_group_size`: `$this->min_group_size`
  - `opens_on`: `$this->opens_on?->toDateString()`
  - `closes_on`: `$this->closes_on?->toDateString()`
  - `has_answered`: `$this->when(isset($this->resource->has_answered), fn(): bool => (bool) $this->resource->has_answered)`
  - `questions`: `$this->whenLoaded('questions', fn(): array => $this->questions->map(static fn($question): array => ['id' => $question->id, 'position' => $question->position, 'prompt' => $question->prompt, 'question_type' => $question->question_type, 'is_required' => $question->is_required])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $survey`
- **Eager Loading (`with`/`load`)**: `'questions'`
- **Service / Action Calls**: `$this->surveys->open()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/talent-learning/surveys/{id}/responses`

- **Route Name**: `api.v1.talent-learning.surveys.respond`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@respond`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TalentLearning\Http\Requests\SurveyResponseRequest`
  - **Regole**:
    - `answers`: `['required', 'array', 'min:1', 'max:60']`
    - `answers.*.question_id`: `['required', 'uuid']`
    - `answers.*.value`: `['nullable', 'integer']`
    - `answers.*.text`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 204, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $survey`
- **Service / Action Calls**: `$this->surveys->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/talent-learning/surveys/{id}/results`

- **Route Name**: `api.v1.talent-learning.surveys.results`
- **Action**: `Modules\TalentLearning\Http\Controllers\SurveyController@results`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:talent_learning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->surveys->results($survey)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', EngagementSurvey::class`; `'view', $survey`
- **Service / Action Calls**: `$this->surveys->results()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

