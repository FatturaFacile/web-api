# Modulo: ASSOCIATIONS

Totale endpoint: **286**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/association-access/verify` | `api.v1.association-access.verify` | `Modules\Associations\Http\Controllers\AccessVerifyController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:association-reader, Modules\Associations\Http\Middleware\AuthenticateAccessDevice` |
| `GET|HEAD` | `/api/v1/association-area/ballots` | `api.v1.association-area.ballots.index` | `Modules\Associations\Http\Controllers\BallotController@areaIndex` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `POST` | `/api/v1/association-area/ballots/{id}/vote` | `api.v1.association-area.ballots.vote` | `Modules\Associations\Http\Controllers\BallotController@areaVote` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `POST` | `/api/v1/association-area/instalments/{id}/pay` | `api.v1.association-area.instalments.pay` | `Modules\Associations\Http\Controllers\MemberAreaController@pay` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/instructor/courses` | `api.v1.association-area.instructor.courses` | `Modules\Associations\Http\Controllers\MemberAreaController@instructorCourses` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `POST` | `/api/v1/association-area/instructor/courses/{id}/attendance` | `api.v1.association-area.instructor.attendance` | `Modules\Associations\Http\Controllers\MemberAreaController@instructorAttendance` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/instructor/courses/{id}/participants` | `api.v1.association-area.instructor.participants` | `Modules\Associations\Http\Controllers\MemberAreaController@instructorParticipants` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/me` | `api.v1.association-area.me` | `Modules\Associations\Http\Controllers\MemberAreaController@me` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `PUT` | `/api/v1/association-area/me/contact` | `api.v1.association-area.me.contact` | `Modules\Associations\Http\Controllers\MemberAreaController@updateContact` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{id}/authorizations` | `api.v1.association-area.members.authorizations` | `Modules\Associations\Http\Controllers\MemberAreaController@authorizations` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{id}/calendar` | `api.v1.association-area.members.calendar` | `Modules\Associations\Http\Controllers\MemberAreaController@memberCalendar` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{id}/card` | `api.v1.association-area.members.card` | `Modules\Associations\Http\Controllers\MemberAreaController@card` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{id}/card/pdf` | `api.v1.association-area.members.card.pdf` | `Modules\Associations\Http\Controllers\MemberAreaController@cardPdf` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `PUT` | `/api/v1/association-area/members/{id}/contact` | `api.v1.association-area.members.contact` | `Modules\Associations\Http\Controllers\MemberAreaController@updateWardContact` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{id}/documents` | `api.v1.association-area.members.documents` | `Modules\Associations\Http\Controllers\MemberAreaController@documents` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{id}/fees` | `api.v1.association-area.members.fees` | `Modules\Associations\Http\Controllers\MemberAreaController@fees` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{id}/receipts` | `api.v1.association-area.members.receipts` | `Modules\Associations\Http\Controllers\MemberAreaController@receiptList` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `POST` | `/api/v1/association-area/members/{memberId}/authorizations/{id}/sign` | `api.v1.association-area.members.authorizations.sign` | `Modules\Associations\Http\Controllers\MemberAreaController@signAuthorization` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/members/{memberId}/documents/{id}/download` | `api.v1.association-area.members.documents.download` | `Modules\Associations\Http\Controllers\MemberAreaController@downloadDocument` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `GET|HEAD` | `/api/v1/association-area/receipts/{id}/pdf` | `api.v1.association-area.receipts.pdf` | `Modules\Associations\Http\Controllers\MemberAreaController@receiptPdf` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-area, Modules\Associations\Http\Middleware\AuthenticateMemberArea` |
| `POST` | `/api/v1/association-payments/callback` | `api.v1.association-payments.callback` | `Modules\Associations\Http\Controllers\PaymentCallbackController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:association-payment` |
| `GET|HEAD` | `/api/v1/association-public/enrolment/{token}` | `api.v1.association-public.show` | `Modules\Associations\Http\Controllers\PublicEnrolmentController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-public, Modules\Associations\Http\Middleware\ResolveEnrolmentForm` |
| `POST` | `/api/v1/association-public/enrolment/{token}` | `api.v1.association-public.submit` | `Modules\Associations\Http\Controllers\PublicEnrolmentController@submit` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-public, Modules\Associations\Http\Middleware\ResolveEnrolmentForm, Illuminate\Routing\Middleware\ThrottleRequests:association-enrolment` |
| `GET|HEAD` | `/api/v1/association-public/enrolment/{token}/applications/{trackingCode}` | `api.v1.association-public.track` | `Modules\Associations\Http\Controllers\PublicEnrolmentController@track` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-public, Modules\Associations\Http\Middleware\ResolveEnrolmentForm` |
| `GET|HEAD` | `/api/v1/association-public/enrolment/{token}/documents/{documentId}` | `api.v1.association-public.documents` | `Modules\Associations\Http\Controllers\PublicEnrolmentController@document` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:association-public, Modules\Associations\Http\Middleware\ResolveEnrolmentForm` |
| `GET|HEAD` | `/api/v1/associations/access-areas/{id}/occupancy` | `api.v1.associations.access-areas.occupancy` | `Modules\Associations\Http\Controllers\AccessAdminController@occupancy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/access-devices` | `api.v1.associations.access-devices.index` | `Modules\Associations\Http\Controllers\AccessAdminController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/access-devices` | `api.v1.associations.access-devices.store` | `Modules\Associations\Http\Controllers\AccessAdminController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/access-devices/{id}/deactivate` | `api.v1.associations.access-devices.deactivate` | `Modules\Associations\Http\Controllers\AccessAdminController@deactivate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/access-devices/{id}/rotate-secret` | `api.v1.associations.access-devices.rotate-secret` | `Modules\Associations\Http\Controllers\AccessAdminController@rotate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/access-logs` | `api.v1.associations.access-logs.index` | `Modules\Associations\Http\Controllers\AccessAdminController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/agenda-items/{id}` | `api.v1.associations.agenda-items.destroy` | `Modules\Associations\Http\Controllers\MeetingController@removeAgendaItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/agenda-items/{id}/decision` | `api.v1.associations.agenda-items.decision` | `Modules\Associations\Http\Controllers\MeetingController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/archive` | `api.v1.associations.archive` | `Modules\Associations\Http\Controllers\LegalBookController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/authorizations/{id}/revoke` | `api.v1.associations.authorizations.revoke` | `Modules\Associations\Http\Controllers\GuardianController@revokeAuthorization` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/ballots/{id}` | `api.v1.associations.ballots.show` | `Modules\Associations\Http\Controllers\BallotController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/ballots/{id}/close` | `api.v1.associations.ballots.close` | `Modules\Associations\Http\Controllers\BallotController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/ballots/{id}/open` | `api.v1.associations.ballots.open` | `Modules\Associations\Http\Controllers\BallotController@open` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/ballots/{id}/votes` | `api.v1.associations.ballots.votes` | `Modules\Associations\Http\Controllers\BallotController@recordVote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/bookings` | `api.v1.associations.bookings.index` | `Modules\Associations\Http\Controllers\BookingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/bookings` | `api.v1.associations.bookings.store` | `Modules\Associations\Http\Controllers\BookingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/bookings/{id}/cancel` | `api.v1.associations.bookings.cancel` | `Modules\Associations\Http\Controllers\BookingController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/books/{book}` | `api.v1.associations.books.show` | `Modules\Associations\Http\Controllers\LegalBookController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/books/{book}/csv` | `api.v1.associations.books.csv` | `Modules\Associations\Http\Controllers\LegalBookController@csv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/books/{book}/pdf` | `api.v1.associations.books.pdf` | `Modules\Associations\Http\Controllers\LegalBookController@printable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/campaigns/{id}/expenses` | `api.v1.associations.campaigns.expenses.store` | `Modules\Associations\Http\Controllers\FundraisingController@campaignExpense` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/campaigns/{id}/report` | `api.v1.associations.campaigns.report` | `Modules\Associations\Http\Controllers\FundraisingController@campaignReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/catalogs/{catalog}` | `api.v1.associations.catalogs.index` | `Modules\Associations\Http\Controllers\CatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/catalogs/{catalog}` | `api.v1.associations.catalogs.store` | `Modules\Associations\Http\Controllers\CatalogController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/catalogs/{catalog}/{id}` | `api.v1.associations.catalogs.show` | `Modules\Associations\Http\Controllers\CatalogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/catalogs/{catalog}/{id}` | `api.v1.associations.catalogs.update` | `Modules\Associations\Http\Controllers\CatalogController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/catalogs/{catalog}/{id}` | `api.v1.associations.catalogs.destroy` | `Modules\Associations\Http\Controllers\CatalogController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/certificates/expired` | `api.v1.associations.certificates.expired` | `Modules\Associations\Http\Controllers\CertificateController@expired` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/certificates/expiring` | `api.v1.associations.certificates.expiring` | `Modules\Associations\Http\Controllers\CertificateController@expiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/certificates/{id}` | `api.v1.associations.certificates.destroy` | `Modules\Associations\Http\Controllers\CertificateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/certificates/{id}/download` | `api.v1.associations.certificates.download` | `Modules\Associations\Http\Controllers\CertificateController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/contacts/{id}/area-link` | `api.v1.associations.contacts.area-link.send` | `Modules\Associations\Http\Controllers\GuardianController@sendAreaLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/contacts/{id}/area-link` | `api.v1.associations.contacts.area-link.revoke` | `Modules\Associations\Http\Controllers\GuardianController@revokeAreaLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/course-enrolments/{id}/withdraw` | `api.v1.associations.course-enrolments.withdraw` | `Modules\Associations\Http\Controllers\CourseController@withdraw` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/course-instructors/{id}` | `api.v1.associations.course-instructors.destroy` | `Modules\Associations\Http\Controllers\CourseController@removeInstructor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/course-schedules/{id}` | `api.v1.associations.course-schedules.destroy` | `Modules\Associations\Http\Controllers\CourseController@destroySchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/course-suspensions/{id}` | `api.v1.associations.course-suspensions.destroy` | `Modules\Associations\Http\Controllers\CourseController@destroySuspension` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/courses` | `api.v1.associations.courses.index` | `Modules\Associations\Http\Controllers\CourseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses` | `api.v1.associations.courses.store` | `Modules\Associations\Http\Controllers\CourseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/courses/{id}` | `api.v1.associations.courses.show` | `Modules\Associations\Http\Controllers\CourseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/courses/{id}` | `api.v1.associations.courses.update` | `Modules\Associations\Http\Controllers\CourseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/courses/{id}` | `api.v1.associations.courses.destroy` | `Modules\Associations\Http\Controllers\CourseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/courses/{id}/attendance` | `api.v1.associations.courses.attendance.index` | `Modules\Associations\Http\Controllers\CourseController@attendanceList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/attendance` | `api.v1.associations.courses.attendance.store` | `Modules\Associations\Http\Controllers\CourseController@recordAttendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/book-lessons` | `api.v1.associations.courses.book-lessons` | `Modules\Associations\Http\Controllers\CourseController@bookLessons` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/courses/{id}/calendar` | `api.v1.associations.courses.calendar` | `Modules\Associations\Http\Controllers\CourseController@calendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/check-in` | `api.v1.associations.courses.check-in` | `Modules\Associations\Http\Controllers\EventController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/enrolments` | `api.v1.associations.courses.enrolments.store` | `Modules\Associations\Http\Controllers\CourseController@enrol` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/instructors` | `api.v1.associations.courses.instructors.store` | `Modules\Associations\Http\Controllers\CourseController@assignInstructor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/courses/{id}/participants` | `api.v1.associations.courses.participants` | `Modules\Associations\Http\Controllers\CourseController@participants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/courses/{id}/registrations` | `api.v1.associations.courses.registrations` | `Modules\Associations\Http\Controllers\EventController@registrations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/schedules` | `api.v1.associations.courses.schedules.store` | `Modules\Associations\Http\Controllers\CourseController@storeSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/suspensions` | `api.v1.associations.courses.suspensions.store` | `Modules\Associations\Http\Controllers\CourseController@storeSuspension` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/courses/{id}/ticket-types` | `api.v1.associations.courses.ticket-types.store` | `Modules\Associations\Http\Controllers\EventController@storeTicketType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/credentials/{id}` | `api.v1.associations.credentials.revoke` | `Modules\Associations\Http\Controllers\MembershipController@revokeCredential` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/donation-receipts/{id}/cancel` | `api.v1.associations.donation-receipts.cancel` | `Modules\Associations\Http\Controllers\FundraisingController@cancelReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/donation-receipts/{id}/pdf` | `api.v1.associations.donation-receipts.pdf` | `Modules\Associations\Http\Controllers\FundraisingController@receiptPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/donations` | `api.v1.associations.donations.index` | `Modules\Associations\Http\Controllers\FundraisingController@donations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/donations` | `api.v1.associations.donations.store` | `Modules\Associations\Http\Controllers\FundraisingController@recordDonation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/donations/{id}/receipt` | `api.v1.associations.donations.receipt` | `Modules\Associations\Http\Controllers\FundraisingController@issueReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/enrolment-applications` | `api.v1.associations.enrolment-applications.index` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@applications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/enrolment-applications/{id}` | `api.v1.associations.enrolment-applications.show` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@showApplication` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/enrolment-applications/{id}/approve` | `api.v1.associations.enrolment-applications.approve` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/enrolment-applications/{id}/reject` | `api.v1.associations.enrolment-applications.reject` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/enrolment-form-documents/{id}` | `api.v1.associations.enrolment-form-documents.destroy` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@destroyFormDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/enrolment-forms` | `api.v1.associations.enrolment-forms.index` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@forms` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/enrolment-forms` | `api.v1.associations.enrolment-forms.store` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@storeForm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/enrolment-forms/{id}` | `api.v1.associations.enrolment-forms.show` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@showForm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/enrolment-forms/{id}` | `api.v1.associations.enrolment-forms.update` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@updateForm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/enrolment-forms/{id}` | `api.v1.associations.enrolment-forms.destroy` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@destroyForm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/enrolment-forms/{id}/documents` | `api.v1.associations.enrolment-forms.documents.store` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@storeFormDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/enrolment-uploads/{id}/download` | `api.v1.associations.enrolment-uploads.download` | `Modules\Associations\Http\Controllers\EnrolmentAdminController@downloadUpload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/event-registrations/{id}/cancel` | `api.v1.associations.event-registrations.cancel` | `Modules\Associations\Http\Controllers\EventController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/fee-assignments` | `api.v1.associations.fee-assignments.index` | `Modules\Associations\Http\Controllers\FeeController@assignments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/fee-assignments` | `api.v1.associations.fee-assignments.store` | `Modules\Associations\Http\Controllers\FeeController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/fee-assignments/{id}/cancel` | `api.v1.associations.fee-assignments.cancel` | `Modules\Associations\Http\Controllers\FeeController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/fee-payments/{id}/reverse` | `api.v1.associations.fee-payments.reverse` | `Modules\Associations\Http\Controllers\FeeController@reversePayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/five-per-mille` | `api.v1.associations.five-per-mille.index` | `Modules\Associations\Http\Controllers\FundraisingController@fivePerMille` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/five-per-mille` | `api.v1.associations.five-per-mille.store` | `Modules\Associations\Http\Controllers\FundraisingController@recordFivePerMille` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/five-per-mille/{id}/csv` | `api.v1.associations.five-per-mille.csv` | `Modules\Associations\Http\Controllers\FundraisingController@fivePerMilleCsv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/five-per-mille/{id}/expenses` | `api.v1.associations.five-per-mille.expenses.store` | `Modules\Associations\Http\Controllers\FundraisingController@fivePerMilleExpense` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/five-per-mille/{id}/report` | `api.v1.associations.five-per-mille.report` | `Modules\Associations\Http\Controllers\FundraisingController@fivePerMilleReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/guardians/{id}` | `api.v1.associations.guardians.destroy` | `Modules\Associations\Http\Controllers\GuardianController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/instalments` | `api.v1.associations.instalments.index` | `Modules\Associations\Http\Controllers\FeeController@instalments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/instalments/{id}/payment-link` | `api.v1.associations.instalments.payment-link` | `Modules\Associations\Http\Controllers\FeeController@paymentLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/instalments/{id}/payments` | `api.v1.associations.instalments.payments` | `Modules\Associations\Http\Controllers\FeeController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/lex398/entries` | `api.v1.associations.lex398.entries.store` | `Modules\Associations\Http\Controllers\Lex398Controller@record` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/lex398/{year}/monitor` | `api.v1.associations.lex398.monitor` | `Modules\Associations\Http\Controllers\Lex398Controller@monitor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/lex398/{year}/register` | `api.v1.associations.lex398.register` | `Modules\Associations\Http\Controllers\Lex398Controller@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/lex398/{year}/register/csv` | `api.v1.associations.lex398.register.csv` | `Modules\Associations\Http\Controllers\Lex398Controller@csv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/lex398/{year}/sync-invoices` | `api.v1.associations.lex398.sync` | `Modules\Associations\Http\Controllers\Lex398Controller@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/meeting-attachments/{id}/download` | `api.v1.associations.meeting-attachments.download` | `Modules\Associations\Http\Controllers\MeetingController@downloadAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/meeting-participants/{id}` | `api.v1.associations.meeting-participants.destroy` | `Modules\Associations\Http\Controllers\MeetingController@removeParticipant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/meeting-participants/{id}/proxy` | `api.v1.associations.meeting-participants.proxy.destroy` | `Modules\Associations\Http\Controllers\MeetingController@revokeProxy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/meetings` | `api.v1.associations.meetings.index` | `Modules\Associations\Http\Controllers\MeetingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings` | `api.v1.associations.meetings.store` | `Modules\Associations\Http\Controllers\MeetingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/meetings/{id}` | `api.v1.associations.meetings.show` | `Modules\Associations\Http\Controllers\MeetingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/meetings/{id}` | `api.v1.associations.meetings.update` | `Modules\Associations\Http\Controllers\MeetingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/meetings/{id}` | `api.v1.associations.meetings.destroy` | `Modules\Associations\Http\Controllers\MeetingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/agenda-items` | `api.v1.associations.meetings.agenda-items.store` | `Modules\Associations\Http\Controllers\MeetingController@addAgendaItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/attachments` | `api.v1.associations.meetings.attachments.store` | `Modules\Associations\Http\Controllers\MeetingController@attach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/attendance` | `api.v1.associations.meetings.attendance` | `Modules\Associations\Http\Controllers\MeetingController@attendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/ballots` | `api.v1.associations.meetings.ballots.store` | `Modules\Associations\Http\Controllers\BallotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/cancel` | `api.v1.associations.meetings.cancel` | `Modules\Associations\Http\Controllers\MeetingController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/close` | `api.v1.associations.meetings.close` | `Modules\Associations\Http\Controllers\MeetingController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/meetings/{id}/deliveries` | `api.v1.associations.meetings.deliveries` | `Modules\Associations\Http\Controllers\MeetingController@deliveries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/hold` | `api.v1.associations.meetings.hold` | `Modules\Associations\Http\Controllers\MeetingController@hold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/meetings/{id}/letter` | `api.v1.associations.meetings.letter` | `Modules\Associations\Http\Controllers\MeetingController@letter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/minutes` | `api.v1.associations.meetings.minutes.store` | `Modules\Associations\Http\Controllers\MinutesController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/notices` | `api.v1.associations.meetings.notices` | `Modules\Associations\Http\Controllers\MeetingController@sendNotice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/participants` | `api.v1.associations.meetings.participants.store` | `Modules\Associations\Http\Controllers\MeetingController@addParticipants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/meetings/{id}/proxies` | `api.v1.associations.meetings.proxies` | `Modules\Associations\Http\Controllers\MeetingController@grantProxy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/meetings/{id}/quorum` | `api.v1.associations.meetings.quorum` | `Modules\Associations\Http\Controllers\MeetingController@quorum` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/member-documents/expiring` | `api.v1.associations.member-documents.expiring` | `Modules\Associations\Http\Controllers\MemberDocumentController@expiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/member-documents/{id}` | `api.v1.associations.member-documents.destroy` | `Modules\Associations\Http\Controllers\MemberDocumentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/member-documents/{id}/download` | `api.v1.associations.member-documents.download` | `Modules\Associations\Http\Controllers\MemberDocumentController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members` | `api.v1.associations.members.index` | `Modules\Associations\Http\Controllers\MemberController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members` | `api.v1.associations.members.store` | `Modules\Associations\Http\Controllers\MemberController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members/export` | `api.v1.associations.members.export` | `Modules\Associations\Http\Controllers\MemberController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members/{id}` | `api.v1.associations.members.show` | `Modules\Associations\Http\Controllers\MemberController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/members/{id}` | `api.v1.associations.members.update` | `Modules\Associations\Http\Controllers\MemberController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/members/{id}` | `api.v1.associations.members.destroy` | `Modules\Associations\Http\Controllers\MemberController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members/{id}/authorizations` | `api.v1.associations.members.authorizations.index` | `Modules\Associations\Http\Controllers\GuardianController@authorizations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/authorizations` | `api.v1.associations.members.authorizations.store` | `Modules\Associations\Http\Controllers\GuardianController@requestAuthorization` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/badges` | `api.v1.associations.members.badges` | `Modules\Associations\Http\Controllers\MembershipController@registerBadge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members/{id}/certificates` | `api.v1.associations.members.certificates.index` | `Modules\Associations\Http\Controllers\CertificateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/certificates` | `api.v1.associations.members.certificates.store` | `Modules\Associations\Http\Controllers\CertificateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members/{id}/documents` | `api.v1.associations.members.documents.index` | `Modules\Associations\Http\Controllers\MemberDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/documents` | `api.v1.associations.members.documents.store` | `Modules\Associations\Http\Controllers\MemberDocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members/{id}/fee-standing` | `api.v1.associations.members.fee-standing` | `Modules\Associations\Http\Controllers\FeeController@standing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/members/{id}/guardians` | `api.v1.associations.members.guardians.index` | `Modules\Associations\Http\Controllers\GuardianController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/guardians` | `api.v1.associations.members.guardians.store` | `Modules\Associations\Http\Controllers\GuardianController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/qr` | `api.v1.associations.members.qr` | `Modules\Associations\Http\Controllers\MembershipController@reissueQr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/registry-types` | `api.v1.associations.members.registry-types` | `Modules\Associations\Http\Controllers\MemberController@assignType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/members/{id}/social-roles` | `api.v1.associations.members.social-roles` | `Modules\Associations\Http\Controllers\MemberController@assignRole` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/memberships` | `api.v1.associations.memberships.index` | `Modules\Associations\Http\Controllers\MembershipController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/memberships` | `api.v1.associations.memberships.store` | `Modules\Associations\Http\Controllers\MembershipController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/memberships/{id}` | `api.v1.associations.memberships.show` | `Modules\Associations\Http\Controllers\MembershipController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/memberships/{id}/activate` | `api.v1.associations.memberships.activate` | `Modules\Associations\Http\Controllers\MembershipController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/memberships/{id}/card` | `api.v1.associations.memberships.card` | `Modules\Associations\Http\Controllers\MembershipController@card` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/memberships/{id}/cease` | `api.v1.associations.memberships.cease` | `Modules\Associations\Http\Controllers\MembershipController@cease` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/memberships/{id}/renew` | `api.v1.associations.memberships.renew` | `Modules\Associations\Http\Controllers\MembershipController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/memberships/{id}/suspend` | `api.v1.associations.memberships.suspend` | `Modules\Associations\Http\Controllers\MembershipController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/minutes/{id}` | `api.v1.associations.minutes.show` | `Modules\Associations\Http\Controllers\MinutesController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/minutes/{id}` | `api.v1.associations.minutes.update` | `Modules\Associations\Http\Controllers\MinutesController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/minutes/{id}/approve` | `api.v1.associations.minutes.approve` | `Modules\Associations\Http\Controllers\MinutesController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/minutes/{id}/deliveries` | `api.v1.associations.minutes.deliveries` | `Modules\Associations\Http\Controllers\MinutesController@deliveries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/minutes/{id}/distribute` | `api.v1.associations.minutes.distribute` | `Modules\Associations\Http\Controllers\MinutesController@distribute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/minutes/{id}/pdf` | `api.v1.associations.minutes.pdf` | `Modules\Associations\Http\Controllers\MinutesController@printable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/network/affiliates` | `api.v1.associations.network.affiliates.request` | `Modules\Associations\Http\Controllers\NetworkController@requestAffiliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/network/code` | `api.v1.associations.network.code` | `Modules\Associations\Http\Controllers\NetworkController@code` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/network/consents` | `api.v1.associations.network.consents.index` | `Modules\Associations\Http\Controllers\NetworkController@consents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/network/consents/{id}/grant` | `api.v1.associations.network.consents.grant` | `Modules\Associations\Http\Controllers\NetworkController@grant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/network/consents/{id}/withdraw` | `api.v1.associations.network.consents.withdraw` | `Modules\Associations\Http\Controllers\NetworkController@withdraw` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/network/figures` | `api.v1.associations.network.figures` | `Modules\Associations\Http\Controllers\NetworkController@figures` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/network/statements/{year}` | `api.v1.associations.network.statements` | `Modules\Associations\Http\Controllers\NetworkController@statements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/ade-donations/{year}` | `api.v1.associations.nonprofit.ade-donations` | `Modules\Associations\Http\Controllers\DonorCertificateController@ade` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/certificates` | `api.v1.associations.nonprofit.certificates.index` | `Modules\Associations\Http\Controllers\DonorCertificateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/certificates` | `api.v1.associations.nonprofit.certificates.store` | `Modules\Associations\Http\Controllers\DonorCertificateController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/certificates/preview` | `api.v1.associations.nonprofit.certificates.preview` | `Modules\Associations\Http\Controllers\DonorCertificateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/certificates/{id}/cancel` | `api.v1.associations.nonprofit.certificates.cancel` | `Modules\Associations\Http\Controllers\DonorCertificateController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/certificates/{id}/pdf` | `api.v1.associations.nonprofit.certificates.pdf` | `Modules\Associations\Http\Controllers\DonorCertificateController@printCertificate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/dashboard` | `api.v1.associations.nonprofit.dashboard` | `Modules\Associations\Http\Controllers\NonProfitController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/defaults` | `api.v1.associations.nonprofit.defaults` | `Modules\Associations\Http\Controllers\NonProfitController@applyDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/donation-slip` | `api.v1.associations.nonprofit.donation-slip` | `Modules\Associations\Http\Controllers\FeeCampaignController@donationSlip` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/fee-campaigns` | `api.v1.associations.nonprofit.fee-campaigns.index` | `Modules\Associations\Http\Controllers\FeeCampaignController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/fee-campaigns` | `api.v1.associations.nonprofit.fee-campaigns.store` | `Modules\Associations\Http\Controllers\FeeCampaignController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/fee-campaigns/preview` | `api.v1.associations.nonprofit.fee-campaigns.preview` | `Modules\Associations\Http\Controllers\FeeCampaignController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/fee-campaigns/{id}` | `api.v1.associations.nonprofit.fee-campaigns.show` | `Modules\Associations\Http\Controllers\FeeCampaignController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/fee-campaigns/{id}/items` | `api.v1.associations.nonprofit.fee-campaigns.items` | `Modules\Associations\Http\Controllers\FeeCampaignController@items` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/fee-campaigns/{id}/items/{item}/notice` | `api.v1.associations.nonprofit.fee-campaigns.notice` | `Modules\Associations\Http\Controllers\FeeCampaignController@notice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/fee-campaigns/{id}/notices` | `api.v1.associations.nonprofit.fee-campaigns.notices` | `Modules\Associations\Http\Controllers\FeeCampaignController@notices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/fee-campaigns/{id}/retry` | `api.v1.associations.nonprofit.fee-campaigns.retry` | `Modules\Associations\Http\Controllers\FeeCampaignController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/fee-campaigns/{id}/start` | `api.v1.associations.nonprofit.fee-campaigns.start` | `Modules\Associations\Http\Controllers\FeeCampaignController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/fund-balances` | `api.v1.associations.nonprofit.funds.balances` | `Modules\Associations\Http\Controllers\FundProjectController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/funds` | `api.v1.associations.nonprofit.funds.index` | `Modules\Associations\Http\Controllers\FundProjectController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/funds` | `api.v1.associations.nonprofit.funds.store` | `Modules\Associations\Http\Controllers\FundProjectController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/nonprofit/funds/{id}` | `api.v1.associations.nonprofit.funds.update` | `Modules\Associations\Http\Controllers\FundProjectController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/funds/{id}/movements` | `api.v1.associations.nonprofit.funds.movements.index` | `Modules\Associations\Http\Controllers\FundProjectController@movements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/nonprofit/funds/{id}/movements` | `api.v1.associations.nonprofit.funds.movements.store` | `Modules\Associations\Http\Controllers\FundProjectController@recordMovement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/member-directory` | `api.v1.associations.nonprofit.member-directory` | `Modules\Associations\Http\Controllers\NonProfitController@directory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/nonprofit/members/{id}/household` | `api.v1.associations.nonprofit.members.household` | `Modules\Associations\Http\Controllers\NonProfitController@household` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/statements/{year}/fer21` | `api.v1.associations.nonprofit.statements.fer21` | `Modules\Associations\Http\Controllers\NonProfitStatementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/statements/{year}/fer21/csv` | `api.v1.associations.nonprofit.statements.fer21.csv` | `Modules\Associations\Http\Controllers\NonProfitStatementController@csv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/nonprofit/statements/{year}/fer21/pdf` | `api.v1.associations.nonprofit.statements.fer21.pdf` | `Modules\Associations\Http\Controllers\NonProfitStatementController@printStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/activities` | `api.v1.associations.privacy.activities.index` | `Modules\Associations\Http\Controllers\PrivacyController@activities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/activities` | `api.v1.associations.privacy.activities.store` | `Modules\Associations\Http\Controllers\PrivacyController@storeActivity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/privacy/activities/{id}` | `api.v1.associations.privacy.activities.update` | `Modules\Associations\Http\Controllers\PrivacyController@updateActivity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/activities/{id}/finalize` | `api.v1.associations.privacy.activities.finalize` | `Modules\Associations\Http\Controllers\PrivacyController@finalize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/activities/{id}/notice` | `api.v1.associations.privacy.activities.notice` | `Modules\Associations\Http\Controllers\PrivacyController@notice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/activities/{id}/notice/pdf` | `api.v1.associations.privacy.activities.notice.pdf` | `Modules\Associations\Http\Controllers\PrivacyController@noticePdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/activities/{id}/versions` | `api.v1.associations.privacy.activities.versions` | `Modules\Associations\Http\Controllers\PrivacyController@newVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/consents` | `api.v1.associations.privacy.consents.index` | `Modules\Associations\Http\Controllers\PrivacyController@consents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/consents` | `api.v1.associations.privacy.consents.store` | `Modules\Associations\Http\Controllers\PrivacyController@recordConsent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/consents/{id}/withdraw` | `api.v1.associations.privacy.consents.withdraw` | `Modules\Associations\Http\Controllers\PrivacyController@withdrawConsent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/register` | `api.v1.associations.privacy.register` | `Modules\Associations\Http\Controllers\PrivacyController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/register/csv` | `api.v1.associations.privacy.register.csv` | `Modules\Associations\Http\Controllers\PrivacyController@registerCsv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/register/pdf` | `api.v1.associations.privacy.register.pdf` | `Modules\Associations\Http\Controllers\PrivacyController@registerPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/requests` | `api.v1.associations.privacy.requests.index` | `Modules\Associations\Http\Controllers\PrivacyController@requests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/requests` | `api.v1.associations.privacy.requests.store` | `Modules\Associations\Http\Controllers\PrivacyController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/requests/{id}/complete` | `api.v1.associations.privacy.requests.complete` | `Modules\Associations\Http\Controllers\PrivacyController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/requests/{id}/erasure-preview` | `api.v1.associations.privacy.requests.erasure-preview` | `Modules\Associations\Http\Controllers\PrivacyController@erasurePreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/requests/{id}/export` | `api.v1.associations.privacy.requests.export` | `Modules\Associations\Http\Controllers\PrivacyController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations, App\Http\Middleware\AuditSensitiveAccess:DataSubjectRequest,EXPORTED,dsar` |
| `POST` | `/api/v1/associations/privacy/requests/{id}/extend` | `api.v1.associations.privacy.requests.extend` | `Modules\Associations\Http\Controllers\PrivacyController@extend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/privacy/requests/{id}/reject` | `api.v1.associations.privacy.requests.reject` | `Modules\Associations\Http\Controllers\PrivacyController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/privacy/subjects/{id}/appointment` | `api.v1.associations.privacy.subjects.appointment` | `Modules\Associations\Http\Controllers\PrivacyController@appointment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/protocol` | `api.v1.associations.protocol.index` | `Modules\Associations\Http\Controllers\LegalBookController@protocol` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/protocol` | `api.v1.associations.protocol.store` | `Modules\Associations\Http\Controllers\LegalBookController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/protocol/{id}/cancel` | `api.v1.associations.protocol.cancel` | `Modules\Associations\Http\Controllers\LegalBookController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/protocol/{id}/download` | `api.v1.associations.protocol.download` | `Modules\Associations\Http\Controllers\LegalBookController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/receipts` | `api.v1.associations.receipts.index` | `Modules\Associations\Http\Controllers\FeeController@listReceipts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/receipts/{id}/pdf` | `api.v1.associations.receipts.pdf` | `Modules\Associations\Http\Controllers\FeeController@receiptPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/registry-imports` | `api.v1.associations.registry-imports.preview` | `Modules\Associations\Http\Controllers\RegistryImportController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/registry-imports/{id}` | `api.v1.associations.registry-imports.show` | `Modules\Associations\Http\Controllers\RegistryImportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/registry-imports/{id}/commit` | `api.v1.associations.registry-imports.commit` | `Modules\Associations\Http\Controllers\RegistryImportController@commit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/reimbursement-attachments/{id}/download` | `api.v1.associations.reimbursement-attachments.download` | `Modules\Associations\Http\Controllers\ReimbursementController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/reimbursements` | `api.v1.associations.reimbursements.index` | `Modules\Associations\Http\Controllers\ReimbursementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/reimbursements` | `api.v1.associations.reimbursements.store` | `Modules\Associations\Http\Controllers\ReimbursementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/reimbursements/{id}/attachments` | `api.v1.associations.reimbursements.attachments.store` | `Modules\Associations\Http\Controllers\ReimbursementController@attach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/reimbursements/{id}/decision` | `api.v1.associations.reimbursements.decision` | `Modules\Associations\Http\Controllers\ReimbursementController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/reimbursements/{id}/pay` | `api.v1.associations.reimbursements.pay` | `Modules\Associations\Http\Controllers\ReimbursementController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sections/{year}/report` | `api.v1.associations.sections.report` | `Modules\Associations\Http\Controllers\SectionController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/settings` | `api.v1.associations.settings.show` | `Modules\Associations\Http\Controllers\SettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/settings` | `api.v1.associations.settings.update` | `Modules\Associations\Http\Controllers\SettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/shift-assignments/{id}/substitute` | `api.v1.associations.shift-assignments.substitute` | `Modules\Associations\Http\Controllers\VolunteerController@substitute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/shift-assignments/{id}/substitution-request` | `api.v1.associations.shift-assignments.substitution-request` | `Modules\Associations\Http\Controllers\VolunteerController@requestSubstitution` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/shifts/attention` | `api.v1.associations.shifts.attention` | `Modules\Associations\Http\Controllers\VolunteerController@attention` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/shifts/{id}/assignments` | `api.v1.associations.shifts.assignments.store` | `Modules\Associations\Http\Controllers\VolunteerController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/shifts/{id}/availability` | `api.v1.associations.shifts.availability` | `Modules\Associations\Http\Controllers\VolunteerController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/shifts/{id}/coverage` | `api.v1.associations.shifts.coverage` | `Modules\Associations\Http\Controllers\VolunteerController@coverage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/sponsor-contracts/{id}/document` | `api.v1.associations.sponsor-contracts.document.store` | `Modules\Associations\Http\Controllers\FundraisingController@attachContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sponsor-contracts/{id}/document` | `api.v1.associations.sponsor-contracts.document` | `Modules\Associations\Http\Controllers\FundraisingController@downloadContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/sport-contracts/{id}/document` | `api.v1.associations.sport-contracts.document.store` | `Modules\Associations\Http\Controllers\SportWorkController@attach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport-contracts/{id}/document` | `api.v1.associations.sport-contracts.document` | `Modules\Associations\Http\Controllers\SportWorkController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport/compensations` | `api.v1.associations.sport.compensations.index` | `Modules\Associations\Http\Controllers\SportWorkController@compensations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/sport/compensations` | `api.v1.associations.sport.compensations.store` | `Modules\Associations\Http\Controllers\SportWorkController@record` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport/expiries` | `api.v1.associations.sport.expiries` | `Modules\Associations\Http\Controllers\SportWorkController@expiries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport/{year}/accountant-csv` | `api.v1.associations.sport.accountant-csv` | `Modules\Associations\Http\Controllers\SportWorkController@accountantCsv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport/{year}/registry-csv` | `api.v1.associations.sport.registry-csv` | `Modules\Associations\Http\Controllers\SportWorkController@registryCsv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport/{year}/single-book` | `api.v1.associations.sport.single-book` | `Modules\Associations\Http\Controllers\SportWorkController@singleBook` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport/{year}/single-book/csv` | `api.v1.associations.sport.single-book.csv` | `Modules\Associations\Http\Controllers\SportWorkController@singleBookCsv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/sport/{year}/thresholds` | `api.v1.associations.sport.thresholds` | `Modules\Associations\Http\Controllers\SportWorkController@thresholds` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statement-filings/{id}/csv` | `api.v1.associations.statement-filings.csv` | `Modules\Associations\Http\Controllers\StatementController@csv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/statement-filings/{id}/filed` | `api.v1.associations.statement-filings.filed` | `Modules\Associations\Http\Controllers\StatementController@markFiled` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statement-filings/{id}/pdf` | `api.v1.associations.statement-filings.pdf` | `Modules\Associations\Http\Controllers\StatementController@printable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/filings` | `api.v1.associations.statements.filings.index` | `Modules\Associations\Http\Controllers\StatementController@filingsIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/mappings` | `api.v1.associations.statements.mappings.index` | `Modules\Associations\Http\Controllers\StatementController@mappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/statements/mappings` | `api.v1.associations.statements.mappings.store` | `Modules\Associations\Http\Controllers\StatementController@storeMapping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/statements/mappings/{id}` | `api.v1.associations.statements.mappings.update` | `Modules\Associations\Http\Controllers\StatementController@updateMapping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `DELETE` | `/api/v1/associations/statements/mappings/{id}` | `api.v1.associations.statements.mappings.destroy` | `Modules\Associations\Http\Controllers\StatementController@destroyMapping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/schemes` | `api.v1.associations.statements.schemes` | `Modules\Associations\Http\Controllers\StatementController@schemes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/{year}/balance-sheet` | `api.v1.associations.statements.balance-sheet` | `Modules\Associations\Http\Controllers\StatementController@balanceSheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/{year}/cash-report` | `api.v1.associations.statements.cash-report` | `Modules\Associations\Http\Controllers\StatementController@cashReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/{year}/checks` | `api.v1.associations.statements.checks` | `Modules\Associations\Http\Controllers\StatementController@checks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/statements/{year}/filings` | `api.v1.associations.statements.filings.store` | `Modules\Associations\Http\Controllers\StatementController@prepare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/{year}/management-report` | `api.v1.associations.statements.management-report` | `Modules\Associations\Http\Controllers\StatementController@managementReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/statements/{year}/mission-report` | `api.v1.associations.statements.mission-report` | `Modules\Associations\Http\Controllers\StatementController@missionReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `PUT` | `/api/v1/associations/statements/{year}/mission-report` | `api.v1.associations.statements.mission-report.save` | `Modules\Associations\Http\Controllers\StatementController@saveMissionReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `POST` | `/api/v1/associations/ticket-types/{id}/registrations` | `api.v1.associations.ticket-types.registrations.store` | `Modules\Associations\Http\Controllers\EventController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/volunteers/expiries` | `api.v1.associations.volunteers.expiries` | `Modules\Associations\Http\Controllers\VolunteerController@expiries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |
| `GET|HEAD` | `/api/v1/associations/volunteers/year/{year}` | `api.v1.associations.volunteers.year` | `Modules\Associations\Http\Controllers\VolunteerController@ofYear` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/association-access/verify`

- **Route Name**: `api.v1.association-access.verify`
- **Action**: `Modules\Associations\Http\Controllers\AccessVerifyController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:association-reader`, `Modules\Associations\Http\Middleware\AuthenticateAccessDevice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\VerifyAccessRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `credential`: `['required', 'string', 'max:255']`
    - `direction`: `['sometimes', 'nullable', Rule::in(['in', 'out'])]`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => $this->verifier->verify($device, (string) $request->validated('credential'), $request->validated('direction'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->verifier->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/ballots`

- **Route Name**: `api.v1.association-area.ballots.index`
- **Action**: `Modules\Associations\Http\Controllers\BallotController@areaIndex`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ballots->openBallotsFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/association-area/ballots/{id}/vote`

- **Route Name**: `api.v1.association-area.ballots.vote`
- **Action**: `Modules\Associations\Http\Controllers\BallotController@areaVote`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\CastVoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `choice`: `['required', 'string', 'max:100']`
    - `on_behalf_of`: `['sometimes', 'nullable', 'uuid']`
    - `participant_id`: `['sometimes', 'uuid']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `response()->json(['data' => ['recorded' => true]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ballots->vote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/association-area/instalments/{id}/pay`

- **Route Name**: `api.v1.association-area.instalments.pay`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@pay`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 404)
- **Inline Response**: `response()->json(['data' => ['url' => $result['url'], 'amount' => $result['link']->amount, 'expires_at' => $result['link']->expires_at]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'assignment'`
- **Service / Action Calls**: `$this->paymentLinks->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/instructor/courses`

- **Route Name**: `api.v1.association-area.instructor.courses`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@instructorCourses`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->access($request)->courses->map(static fn(Course $course): array => ['id' => $course->id, 'title' => $course->title, 'kind' => $course->kind, 'starts_on' => $course->starts_on->toDateString(), 'ends_on' => $course->ends_on?->toDateString()])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/association-area/instructor/courses/{id}/attendance`

- **Route Name**: `api.v1.association-area.instructor.attendance`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@instructorAttendance`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\AttendanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['required', 'date']`
    - `entries`: `['required', 'array', 'min:1', 'max:500']`
    - `entries.*.member_id`: `['required', 'uuid', 'distinct', TenantRules::exists('assoc_members')]`
    - `entries.*.status`: `['required', Rule::in([Attendance::Present, Attendance::Absent])]`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => array_map(static fn(array $entry): array => array_diff_key($entry, ['package_exhausted' => true]), $result)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attendance->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/instructor/courses/{id}/participants`

- **Route Name**: `api.v1.association-area.instructor.participants`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@instructorParticipants`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $participants->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'member.contact'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/me`

- **Route Name**: `api.v1.association-area.me`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@me`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\Associations\Http\Resources\AreaMemberResource`
  - `id`: `$this->id`
  - `status`: `$this->status`
  - `first_name`: `$this->contact?->first_name`
  - `last_name`: `$this->contact?->last_name`
  - `email`: `$this->contact?->email`
  - `phone`: `$this->contact?->phone`
  - `is_minor`: `$this->isMinor()`
  - `birth_date`: `$this->birth_date`
  - `birth_place`: `$this->birth_place`
  - `tax_code`: `$this->tax_code`
  - `allergies`: `$this->allergies`
  - `emergency_contact`: `$this->emergency_contact`
  - `custom_fields`: `$this->custom_fields ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/association-area/me/contact`

- **Route Name**: `api.v1.association-area.me.contact`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@updateContact`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\UpdateAreaContactRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `['sometimes', 'email:rfc', 'max:255']`
    - `phone`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `address`: `['sometimes', 'array']`
    - `address.street`: `['required_with:address', 'string', 'max:255']`
    - `address.house_number`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `address.postal_code`: `['required_with:address', 'string', 'max:20']`
    - `address.city`: `['required_with:address', 'string', 'max:255']`
    - `address.state_canton`: `['sometimes', 'nullable', 'string', 'max:50']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => ['email' => $contact->email, 'phone' => $contact->phone]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->updateContactData()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{id}/authorizations`

- **Route Name**: `api.v1.association-area.members.authorizations`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@authorizations`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{id}/calendar`

- **Route Name**: `api.v1.association-area.members.calendar`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@memberCalendar`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `from` (default: `CarbonImmutable::today(`)
  - `to` (default: `$from->addMonth(`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $courses->flatMap(fn(Course $course): array => $this->calendar->occurrences($course, $from, $to))->sortBy(['date', 'starts_at'])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->calendar->occurrences()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{id}/card`

- **Route Name**: `api.v1.association-area.members.card`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@card`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['membership_id' => $membership?->id, 'card_number' => $membership?->card_number, 'status' => $membership?->status, 'valid_to' => $membership?->valid_to?->toDateString(), 'qr' => $membership === null || $credential === null ? null : $this->credentials->qrPayload($credential)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->credentials->currentQr()`, `$this->credentials->qrPayload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{id}/card/pdf`

- **Route Name**: `api.v1.association-area.members.card.pdf`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@cardPdf`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['member.contact', 'year', 'membershipType']`
- **Service / Action Calls**: `$this->cards->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/association-area/members/{id}/contact`

- **Route Name**: `api.v1.association-area.members.contact`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@updateWardContact`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\UpdateAreaContactRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `['sometimes', 'email:rfc', 'max:255']`
    - `phone`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `address`: `['sometimes', 'array']`
    - `address.street`: `['required_with:address', 'string', 'max:255']`
    - `address.house_number`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `address.postal_code`: `['required_with:address', 'string', 'max:20']`
    - `address.city`: `['required_with:address', 'string', 'max:255']`
    - `address.state_canton`: `['sometimes', 'nullable', 'string', 'max:50']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => ['email' => $contact->email, 'phone' => $contact->phone]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->updateContactData()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{id}/documents`

- **Route Name**: `api.v1.association-area.members.documents`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@documents`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{id}/fees`

- **Route Name**: `api.v1.association-area.members.fees`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@fees`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['standing' => $standing, 'color' => $standing->color(), 'assignments' => FeeAssignment::query()->with('instalments')->where('member_id', $member->id)->orderByDesc('starts_on')->get()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'instalments'`
- **Service / Action Calls**: `$this->standings->of()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{id}/receipts`

- **Route Name**: `api.v1.association-area.members.receipts`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@receiptList`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/association-area/members/{memberId}/authorizations/{id}/sign`

- **Route Name**: `api.v1.association-area.members.authorizations.sign`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@signAuthorization`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `memberId`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SignAuthorizationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signed_name`: `['required', 'string', 'min:3', 'max:255']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->guardians->sign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/members/{memberId}/documents/{id}/download`

- **Route Name**: `api.v1.association-area.members.documents.download`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@downloadDocument`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `memberId`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->files->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-area/receipts/{id}/pdf`

- **Route Name**: `api.v1.association-area.receipts.pdf`
- **Action**: `Modules\Associations\Http\Controllers\MemberAreaController@receiptPdf`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-area`, `Modules\Associations\Http\Middleware\AuthenticateMemberArea`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->receipts->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/association-payments/callback`

- **Route Name**: `api.v1.association-payments.callback`
- **Action**: `Modules\Associations\Http\Controllers\PaymentCallbackController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:association-payment`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => ['status' => $this->paymentLinks->handleCallback($request)?->status ?? 'ignored']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentLinks->handleCallback()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-public/enrolment/{token}`

- **Route Name**: `api.v1.association-public.show`
- **Action**: `Modules\Associations\Http\Controllers\PublicEnrolmentController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-public`, `Modules\Associations\Http\Middleware\ResolveEnrolmentForm`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['association' => $form->tenant->name, 'title' => $form->title, 'description' => $form->description, 'is_open' => $form->isOpen(), 'fields' => $form->fields ?? [], 'documents' => $form->documents->map(static fn(EnrolmentFormDocument $document): array => ['id' => $document->id, 'title' => $document->title, 'mode' => $document->mode, 'has_template' => $document->path !== null])]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/association-public/enrolment/{token}`

- **Route Name**: `api.v1.association-public.submit`
- **Action**: `Modules\Associations\Http\Controllers\PublicEnrolmentController@submit`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-public`, `Modules\Associations\Http\Middleware\ResolveEnrolmentForm`, `Illuminate\Routing\Middleware\ThrottleRequests:association-enrolment`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SubmitEnrolmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `first_name`: `['required', 'string', 'max:255']`
    - `last_name`: `['required', 'string', 'max:255']`
    - `email`: `['required', 'email:rfc', 'max:255']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `birth_date`: `['required', 'date_format:Y-m-d', 'before:today']`
    - `birth_place`: `['nullable', 'string', 'max:255']`
    - `gender`: `['nullable', 'string', 'max:20']`
    - `tax_code`: `['required', 'string', 'max:30']`
    - `privacy_accepted`: `['accepted']`
    - `website`: `['prohibited']`
    - `guardian_first_name`: `[$needsGuardian, 'nullable', 'string', 'max:255']`
    - `guardian_last_name`: `[$needsGuardian, 'nullable', 'string', 'max:255']`
    - `guardian_email`: `[$needsGuardian, 'nullable', 'email:rfc', 'max:255']`
    - `guardian_phone`: `['nullable', 'string', 'max:50']`
    - `guardian_relationship`: `['nullable', 'string', 'max:50']`
    - `extra`: `['sometimes', 'array']`
    - `documents`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `response()->json(['data' => ['tracking_code' => $result['tracking_code'], 'received' => true]], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->enrolment->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$form->isOpen())`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-public/enrolment/{token}/applications/{trackingCode}`

- **Route Name**: `api.v1.association-public.track`
- **Action**: `Modules\Associations\Http\Controllers\PublicEnrolmentController@track`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-public`, `Modules\Associations\Http\Middleware\ResolveEnrolmentForm`

#### Parametri di Route e Query String
- **Route Params**: `token`, `trackingCode`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['status' => $application->status === ApplicationStatus::PendingBoard ? ApplicationStatus::Submitted : $application->status]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/association-public/enrolment/{token}/documents/{documentId}`

- **Route Name**: `api.v1.association-public.documents`
- **Action**: `Modules\Associations\Http\Controllers\PublicEnrolmentController@document`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:association-public`, `Modules\Associations\Http\Middleware\ResolveEnrolmentForm`

#### Parametri di Route e Query String
- **Route Params**: `token`, `documentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->files->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/access-areas/{id}/occupancy`

- **Route Name**: `api.v1.associations.access-areas.occupancy`
- **Action**: `Modules\Associations\Http\Controllers\AccessAdminController@occupancy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['occupancy' => $this->verifier->occupancy($area), 'capacity' => $area->capacity]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->verifier->occupancy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/access-devices`

- **Route Name**: `api.v1.associations.access-devices.index`
- **Action**: `Modules\Associations\Http\Controllers\AccessAdminController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/access-devices`

- **Route Name**: `api.v1.associations.access-devices.store`
- **Action**: `Modules\Associations\Http\Controllers\AccessAdminController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RegisterDeviceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `area_id`: `['required', 'uuid', TenantRules::exists('assoc_access_areas')]`
    - `name`: `['required', 'string', 'max:255']`
    - `direction`: `['sometimes', Rule::in(['in', 'out', 'both'])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => [...$result['device']->toArray(), 'secret' => $result['secret']]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->devices->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/access-devices/{id}/deactivate`

- **Route Name**: `api.v1.associations.access-devices.deactivate`
- **Action**: `Modules\Associations\Http\Controllers\AccessAdminController@deactivate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/access-devices/{id}/rotate-secret`

- **Route Name**: `api.v1.associations.access-devices.rotate-secret`
- **Action**: `Modules\Associations\Http\Controllers\AccessAdminController@rotate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['secret' => $this->devices->rotateSecret(AccessDevice::query()->findOrFail($id))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->devices->rotateSecret()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/access-logs`

- **Route Name**: `api.v1.associations.access-logs.index`
- **Action**: `Modules\Associations\Http\Controllers\AccessAdminController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `area_id`
  - `member_id`
  - `decision`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/agenda-items/{id}`

- **Route Name**: `api.v1.associations.agenda-items.destroy`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@removeAgendaItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->removeAgendaItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/agenda-items/{id}/decision`

- **Route Name**: `api.v1.associations.agenda-items.decision`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `approved`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\DecideAgendaItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `approved`: `['required', 'boolean']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'meeting'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/archive`

- **Route Name**: `api.v1.associations.archive`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
  - `from`: `['sometimes', 'nullable', 'date']`
  - `to`: `['sometimes', 'nullable', 'date']`
  - `body`: `['sometimes', 'nullable', 'in:assembly,board,other']`
  - `member_id`: `['sometimes', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->books->search($filters)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->books->search()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/authorizations/{id}/revoke`

- **Route Name**: `api.v1.associations.authorizations.revoke`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@revokeAuthorization`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $authorization`
- **Service / Action Calls**: `$this->guardians->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/ballots/{id}`

- **Route Name**: `api.v1.associations.ballots.show`
- **Action**: `Modules\Associations\Http\Controllers\BallotController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ballots->tally()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/ballots/{id}/close`

- **Route Name**: `api.v1.associations.ballots.close`
- **Action**: `Modules\Associations\Http\Controllers\BallotController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ballots->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/ballots/{id}/open`

- **Route Name**: `api.v1.associations.ballots.open`
- **Action**: `Modules\Associations\Http\Controllers\BallotController@open`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'meeting'`
- **Service / Action Calls**: `$this->ballots->open()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/ballots/{id}/votes`

- **Route Name**: `api.v1.associations.ballots.votes`
- **Action**: `Modules\Associations\Http\Controllers\BallotController@recordVote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\CastVoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `choice`: `['required', 'string', 'max:100']`
    - `on_behalf_of`: `['sometimes', 'nullable', 'uuid']`
    - `participant_id`: `['sometimes', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['recorded' => true]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ballots->vote()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($ballot->is_secret)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/bookings`

- **Route Name**: `api.v1.associations.bookings.index`
- **Action**: `Modules\Associations\Http\Controllers\BookingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `resource_id`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ResourceBooking::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/bookings`

- **Route Name**: `api.v1.associations.bookings.store`
- **Action**: `Modules\Associations\Http\Controllers\BookingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resource_id`: `['required', 'uuid', TenantRules::exists('assoc_resources')]`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`
    - `member_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_members')]`
    - `course_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_courses')]`
    - `title`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ResourceBooking::class`
- **Service / Action Calls**: `$this->bookings->book()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/bookings/{id}/cancel`

- **Route Name**: `api.v1.associations.bookings.cancel`
- **Action**: `Modules\Associations\Http\Controllers\BookingController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $booking`
- **Service / Action Calls**: `$this->bookings->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/books/{book}`

- **Route Name**: `api.v1.associations.books.show`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `book`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->books->book($book, $this->year($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->books->book()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/books/{book}/csv`

- **Route Name**: `api.v1.associations.books.csv`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@csv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `book`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->books->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/books/{book}/pdf`

- **Route Name**: `api.v1.associations.books.pdf`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@printable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `book`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->books->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/campaigns/{id}/expenses`

- **Route Name**: `api.v1.associations.campaigns.expenses.store`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@campaignExpense`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `incurred_on`: `['required', 'date']`
    - `description`: `['required', 'string', 'max:500']`
    - `amount`: `['required', 'regex:/^\d{1,12}(\.\d{1,2})?$/', 'not_in:0,0.0,0.00']`
    - `expense_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `payment_method`: `['sometimes', Rule::in(['cash', 'bank'])]`
    - `category_id`: `['sometimes', 'uuid', TenantRules::exists('assoc_expense_categories')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->recordCampaignExpense()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/campaigns/{id}/report`

- **Route Name**: `api.v1.associations.campaigns.report`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@campaignReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->fundraising->campaignReport(Campaign::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->campaignReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/catalogs/{catalog}`

- **Route Name**: `api.v1.associations.catalogs.index`
- **Action**: `Modules\Associations\Http\Controllers\CatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `catalog`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogs->readCapability()`, `$this->catalogs->model()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/catalogs/{catalog}`

- **Route Name**: `api.v1.associations.catalogs.store`
- **Action**: `Modules\Associations\Http\Controllers\CatalogController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `catalog`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveCatalogEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
return app(CatalogRegistry::class)->rules((string) $this->route('catalog'), is_string($id) ? $id : null);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogs->writeCapability()`, `$this->catalogs->model()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/catalogs/{catalog}/{id}`

- **Route Name**: `api.v1.associations.catalogs.show`
- **Action**: `Modules\Associations\Http\Controllers\CatalogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `catalog`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogs->readCapability()`, `$this->catalogs->model()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/catalogs/{catalog}/{id}`

- **Route Name**: `api.v1.associations.catalogs.update`
- **Action**: `Modules\Associations\Http\Controllers\CatalogController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `catalog`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveCatalogEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
return app(CatalogRegistry::class)->rules((string) $this->route('catalog'), is_string($id) ? $id : null);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogs->writeCapability()`, `$this->catalogs->model()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/catalogs/{catalog}/{id}`

- **Route Name**: `api.v1.associations.catalogs.destroy`
- **Action**: `Modules\Associations\Http\Controllers\CatalogController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `catalog`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogs->writeCapability()`, `$this->catalogs->model()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/certificates/expired`

- **Route Name**: `api.v1.associations.certificates.expired`
- **Action**: `Modules\Associations\Http\Controllers\CertificateController@expired`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `member_id`: `$this->member_id`
  - `member_name`: `$this->relationLoaded('member') ? $this->member->displayName() : null`
  - `discipline_id`: `$this->discipline_id`
  - `kind`: `$this->kind`
  - `issued_on`: `$this->issued_on?->toDateString()`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `is_expired`: `$this->expires_on->isPast() && !$this->expires_on->isToday()`
  - `has_file`: `$this->path !== null`
  - `physician`: `$this->physician`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certificates->expired()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/certificates/expiring`

- **Route Name**: `api.v1.associations.certificates.expiring`
- **Action**: `Modules\Associations\Http\Controllers\CertificateController@expiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `days`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `member_id`: `$this->member_id`
  - `member_name`: `$this->relationLoaded('member') ? $this->member->displayName() : null`
  - `discipline_id`: `$this->discipline_id`
  - `kind`: `$this->kind`
  - `issued_on`: `$this->issued_on?->toDateString()`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `is_expired`: `$this->expires_on->isPast() && !$this->expires_on->isToday()`
  - `has_file`: `$this->path !== null`
  - `physician`: `$this->physician`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certificates->expiring()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/certificates/{id}`

- **Route Name**: `api.v1.associations.certificates.destroy`
- **Action**: `Modules\Associations\Http\Controllers\CertificateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/certificates/{id}/download`

- **Route Name**: `api.v1.associations.certificates.download`
- **Action**: `Modules\Associations\Http\Controllers\CertificateController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->files->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/contacts/{id}/area-link`

- **Route Name**: `api.v1.associations.contacts.area-link.send`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@sendAreaLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => __('associations.area_link_sent')], 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->areaTokens->issue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/contacts/{id}/area-link`

- **Route Name**: `api.v1.associations.contacts.area-link.revoke`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@revokeAreaLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->areaTokens->revokeAll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/course-enrolments/{id}/withdraw`

- **Route Name**: `api.v1.associations.course-enrolments.withdraw`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@withdraw`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $enrolment`
- **Service / Action Calls**: `$this->courses->withdraw()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/course-instructors/{id}`

- **Route Name**: `api.v1.associations.course-instructors.destroy`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@removeInstructor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/course-schedules/{id}`

- **Route Name**: `api.v1.associations.course-schedules.destroy`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@destroySchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/course-suspensions/{id}`

- **Route Name**: `api.v1.associations.course-suspensions.destroy`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@destroySuspension`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/courses`

- **Route Name**: `api.v1.associations.courses.index`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `kind`
  - `status`
  - `discipline_id`
  - `year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Course::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses`

- **Route Name**: `api.v1.associations.courses.store`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveCourseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['sometimes', Rule::enum(CourseKind::class)]`
    - `code`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `location`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `year_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_years')]`
    - `discipline_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_disciplines')]`
    - `department_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_departments')]`
    - `resource_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_resources')]`
    - `access_area_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_access_areas')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('cost_centers')]`
    - `fee_plan_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_fee_plans')]`
    - `starts_on`: `['required', 'date']`
    - `ends_on`: `['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']`
    - `capacity`: `['sometimes', 'nullable', 'integer', 'min:1']`
    - `waitlist_enabled`: `['sometimes', 'boolean']`
    - `auto_close_when_full`: `['sometimes', 'boolean']`
    - `registrations_open`: `['sometimes', 'boolean']`
    - `required_certificate`: `['sometimes', 'nullable', Rule::enum(CertificateKind::class)]`
    - `status`: `['sometimes', Rule::in([Course::Active, Course::Cancelled, Course::Ended])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Course::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/courses/{id}`

- **Route Name**: `api.v1.associations.courses.show`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $course`
- **Eager Loading (`with`/`load`)**: `['schedules', 'suspensions', 'instructors.member.contact', 'ticketTypes', 'discipline', 'department', 'resource']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/courses/{id}`

- **Route Name**: `api.v1.associations.courses.update`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveCourseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['sometimes', Rule::enum(CourseKind::class)]`
    - `code`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `location`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `year_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_years')]`
    - `discipline_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_disciplines')]`
    - `department_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_departments')]`
    - `resource_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_resources')]`
    - `access_area_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_access_areas')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('cost_centers')]`
    - `fee_plan_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_fee_plans')]`
    - `starts_on`: `['required', 'date']`
    - `ends_on`: `['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']`
    - `capacity`: `['sometimes', 'nullable', 'integer', 'min:1']`
    - `waitlist_enabled`: `['sometimes', 'boolean']`
    - `auto_close_when_full`: `['sometimes', 'boolean']`
    - `registrations_open`: `['sometimes', 'boolean']`
    - `required_certificate`: `['sometimes', 'nullable', Rule::enum(CertificateKind::class)]`
    - `status`: `['sometimes', Rule::in([Course::Active, Course::Cancelled, Course::Ended])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/courses/{id}`

- **Route Name**: `api.v1.associations.courses.destroy`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $course`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/courses/{id}/attendance`

- **Route Name**: `api.v1.associations.courses.attendance.index`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@attendanceList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $course`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/attendance`

- **Route Name**: `api.v1.associations.courses.attendance.store`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@recordAttendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\AttendanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['required', 'date']`
    - `entries`: `['required', 'array', 'min:1', 'max:500']`
    - `entries.*.member_id`: `['required', 'uuid', 'distinct', TenantRules::exists('assoc_members')]`
    - `entries.*.status`: `['required', Rule::in([Attendance::Present, Attendance::Absent])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Service / Action Calls**: `$this->attendance->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/book-lessons`

- **Route Name**: `api.v1.associations.courses.book-lessons`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@bookLessons`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\PeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['bookings' => $count]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Service / Action Calls**: `$this->bookings->bookCourseLessons()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/courses/{id}/calendar`

- **Route Name**: `api.v1.associations.courses.calendar`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@calendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `from` (default: `CarbonImmutable::today(`)
  - `to` (default: `$from->addMonth(`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->calendar->occurrences($course, $from, $to)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $course`
- **Service / Action Calls**: `$this->calendar->occurrences()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/check-in`

- **Route Name**: `api.v1.associations.courses.check-in`
- **Action**: `Modules\Associations\Http\Controllers\EventController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\CheckInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ticket_code`: `['required', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $event`
- **Service / Action Calls**: `$this->events->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/enrolments`

- **Route Name**: `api.v1.associations.courses.enrolments.store`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@enrol`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MemberReferenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_id`: `['required', 'uuid', TenantRules::exists('assoc_members')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Service / Action Calls**: `$this->courses->enrol()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/instructors`

- **Route Name**: `api.v1.associations.courses.instructors.store`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@assignInstructor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MemberReferenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_id`: `['required', 'uuid', TenantRules::exists('assoc_members')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Service / Action Calls**: `$this->courses->assignInstructor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/courses/{id}/participants`

- **Route Name**: `api.v1.associations.courses.participants`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@participants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $enrolments->map(static fn(CourseEnrolment $enrolment): array => ['enrolment_id' => $enrolment->id, 'member_id' => $enrolment->member_id, 'name' => $enrolment->member->displayName(), 'status' => $enrolment->status, 'waitlist_position' => $enrolment->waitlist_position, 'enrolled_on' => $enrolment->enrolled_on?->toDateString(), 'fee_standing' => ($standings[$enrolment->member_id] ?? null)?->color()])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $course`
- **Eager Loading (`with`/`load`)**: `'member.contact'`
- **Service / Action Calls**: `$this->standings->ofMembers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/courses/{id}/registrations`

- **Route Name**: `api.v1.associations.courses.registrations`
- **Action**: `Modules\Associations\Http\Controllers\EventController@registrations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $event`
- **Eager Loading (`with`/`load`)**: `'ticketType'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/schedules`

- **Route Name**: `api.v1.associations.courses.schedules.store`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@storeSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pattern`: `['required', Rule::enum(ScheduleOccurrence::class)]`
    - `weekday`: `['required_if:pattern,weekday', 'nullable', 'integer', 'between:1,7']`
    - `on_date`: `['required_if:pattern,date', 'nullable', 'date']`
    - `starts_at`: `['required', 'date_format:H:i']`
    - `ends_at`: `['required', 'date_format:H:i', 'after:starts_at']`
    - `resource_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_resources')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/suspensions`

- **Route Name**: `api.v1.associations.courses.suspensions.store`
- **Action**: `Modules\Associations\Http\Controllers\CourseController@storeSuspension`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreSuspensionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `starts_on`: `['required', 'date']`
    - `ends_on`: `['required', 'date', 'after_or_equal:starts_on']`
    - `reason`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $course`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/courses/{id}/ticket-types`

- **Route Name**: `api.v1.associations.courses.ticket-types.store`
- **Action**: `Modules\Associations\Http\Controllers\EventController@storeTicketType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreTicketTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:255']`
    - `price`: `['sometimes', 'regex:/^\d{1,10}(\.\d{1,2})?$/']`
    - `quantity`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $event`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/credentials/{id}`

- **Route Name**: `api.v1.associations.credentials.revoke`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@revokeCredential`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->credentials->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/donation-receipts/{id}/cancel`

- **Route Name**: `api.v1.associations.donation-receipts.cancel`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@cancelReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->cancelReceipt()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/donation-receipts/{id}/pdf`

- **Route Name**: `api.v1.associations.donation-receipts.pdf`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@receiptPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->receiptPdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/donations`

- **Route Name**: `api.v1.associations.donations.index`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@donations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `year`
  - `campaign_id`
  - `donor_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'receipts'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/donations`

- **Route Name**: `api.v1.associations.donations.store`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@recordDonation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordDonationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `donor_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_donors')]`
    - `campaign_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_campaigns')]`
    - `kind`: `['required', Rule::in([Donation::Money, Donation::InKind])]`
    - `amount`: `['required', 'regex:/^\d{1,12}(\.\d{1,2})?$/']`
    - `in_kind_description`: `['required_if:kind,' . Donation::InKind, 'nullable', 'string', 'max:2000']`
    - `received_on`: `['required', 'date', 'before_or_equal:today']`
    - `payment_method`: `[Rule::requiredIf(fn(): bool => $this->input('kind') === Donation::Money && $this->input('payment_channel') === null), 'nullable', Rule::in(['cash', 'bank'])]`
    - `payment_channel`: `['sometimes', 'nullable', Rule::enum(DonationChannel::class)]`
    - `fund_project_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_fund_projects')]`
    - `purpose`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `revenue_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('cost_centers')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->recordDonation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/donations/{id}/receipt`

- **Route Name**: `api.v1.associations.donations.receipt`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@issueReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['donor', 'campaign']`
- **Service / Action Calls**: `$this->fundraising->issueReceipt()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/enrolment-applications`

- **Route Name**: `api.v1.associations.enrolment-applications.index`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@applications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `form_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/enrolment-applications/{id}`

- **Route Name**: `api.v1.associations.enrolment-applications.show`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@showApplication`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'uploads'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/enrolment-applications/{id}/approve`

- **Route Name**: `api.v1.associations.enrolment-applications.approve`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\DecideApplicationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->enrolment->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/enrolment-applications/{id}/reject`

- **Route Name**: `api.v1.associations.enrolment-applications.reject`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\DecideApplicationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->enrolment->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/enrolment-form-documents/{id}`

- **Route Name**: `api.v1.associations.enrolment-form-documents.destroy`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@destroyFormDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/enrolment-forms`

- **Route Name**: `api.v1.associations.enrolment-forms.index`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@forms`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'documents'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/enrolment-forms`

- **Route Name**: `api.v1.associations.enrolment-forms.store`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@storeForm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveEnrolmentFormRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `year_id`: `['required', 'uuid', TenantRules::exists('assoc_years')]`
    - `membership_type_id`: `['required', 'uuid', TenantRules::exists('assoc_membership_types')]`
    - `approval_mode`: `['sometimes', Rule::enum(ApprovalMode::class)]`
    - `is_active`: `['sometimes', 'boolean']`
    - `opens_at`: `['sometimes', 'nullable', 'date']`
    - `closes_at`: `['sometimes', 'nullable', 'date', 'after_or_equal:opens_at']`
    - `fields`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `fields.*.code`: `['required', 'string', 'max:50', 'regex:/^[a-z0-9_]+$/', 'distinct']`
    - `fields.*.label`: `['required', 'string', 'max:255']`
    - `fields.*.type`: `['sometimes', Rule::in(['text', 'number', 'date', 'boolean', 'select'])]`
    - `fields.*.required`: `['sometimes', 'boolean']`
    - `fields.*.options`: `['sometimes', 'array']`
    - `fields.*.options.*`: `['string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/enrolment-forms/{id}`

- **Route Name**: `api.v1.associations.enrolment-forms.show`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@showForm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'documents'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/enrolment-forms/{id}`

- **Route Name**: `api.v1.associations.enrolment-forms.update`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@updateForm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveEnrolmentFormRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `year_id`: `['required', 'uuid', TenantRules::exists('assoc_years')]`
    - `membership_type_id`: `['required', 'uuid', TenantRules::exists('assoc_membership_types')]`
    - `approval_mode`: `['sometimes', Rule::enum(ApprovalMode::class)]`
    - `is_active`: `['sometimes', 'boolean']`
    - `opens_at`: `['sometimes', 'nullable', 'date']`
    - `closes_at`: `['sometimes', 'nullable', 'date', 'after_or_equal:opens_at']`
    - `fields`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `fields.*.code`: `['required', 'string', 'max:50', 'regex:/^[a-z0-9_]+$/', 'distinct']`
    - `fields.*.label`: `['required', 'string', 'max:255']`
    - `fields.*.type`: `['sometimes', Rule::in(['text', 'number', 'date', 'boolean', 'select'])]`
    - `fields.*.required`: `['sometimes', 'boolean']`
    - `fields.*.options`: `['sometimes', 'array']`
    - `fields.*.options.*`: `['string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/enrolment-forms/{id}`

- **Route Name**: `api.v1.associations.enrolment-forms.destroy`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@destroyForm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/enrolment-forms/{id}/documents`

- **Route Name**: `api.v1.associations.enrolment-forms.documents.store`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@storeFormDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreFormDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `mode`: `['required', Rule::enum(DocumentMode::class)]`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:1000']`
    - `file`: `[Rule::requiredIf($this->input('mode') === DocumentMode::DownloadOnly->value), 'nullable', 'file', 'mimes:pdf,doc,docx,jpg,jpeg,png', 'max:' . config('associations.upload_max_kilobytes')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->files->store()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/enrolment-uploads/{id}/download`

- **Route Name**: `api.v1.associations.enrolment-uploads.download`
- **Action**: `Modules\Associations\Http\Controllers\EnrolmentAdminController@downloadUpload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->files->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/event-registrations/{id}/cancel`

- **Route Name**: `api.v1.associations.event-registrations.cancel`
- **Action**: `Modules\Associations\Http\Controllers\EventController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EventRegistration::class`
- **Service / Action Calls**: `$this->events->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/fee-assignments`

- **Route Name**: `api.v1.associations.fee-assignments.index`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@assignments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `member_id`
  - `course_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['instalments', 'member.contact:id,first_name,last_name,company_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/fee-assignments`

- **Route Name**: `api.v1.associations.fee-assignments.store`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\AssignFeeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_id`: `['required', 'uuid', TenantRules::exists('assoc_members')]`
    - `fee_plan_id`: `['required', 'uuid', TenantRules::exists('assoc_fee_plans')]`
    - `starts_on`: `['sometimes', 'nullable', 'date']`
    - `ends_on`: `['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']`
    - `course_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_courses')]`
    - `membership_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_memberships')]`
    - `payer_contact_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('contacts')]`
    - `apply_family_discount`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fees->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/fee-assignments/{id}/cancel`

- **Route Name**: `api.v1.associations.fee-assignments.cancel`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fees->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/fee-payments/{id}/reverse`

- **Route Name**: `api.v1.associations.fee-payments.reverse`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@reversePayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ReversePaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`
    - `reversed_on`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->payments->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/five-per-mille`

- **Route Name**: `api.v1.associations.five-per-mille.index`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@fivePerMille`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/five-per-mille`

- **Route Name**: `api.v1.associations.five-per-mille.store`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@recordFivePerMille`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordFivePerMilleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference_year`: `['required', 'string', 'max:20']`
    - `received_on`: `['required', 'date']`
    - `amount`: `['required', 'regex:/^\d{1,12}(\.\d{1,2})?$/']`
    - `payment_method`: `['sometimes', Rule::in(['cash', 'bank'])]`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->recordFivePerMille()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/five-per-mille/{id}/csv`

- **Route Name**: `api.v1.associations.five-per-mille.csv`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@fivePerMilleCsv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->fivePerMilleCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/five-per-mille/{id}/expenses`

- **Route Name**: `api.v1.associations.five-per-mille.expenses.store`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@fivePerMilleExpense`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `category_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `incurred_on`: `['required', 'date']`
    - `description`: `['required', 'string', 'max:500']`
    - `amount`: `['required', 'regex:/^\d{1,12}(\.\d{1,2})?$/', 'not_in:0,0.0,0.00']`
    - `expense_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `payment_method`: `['sometimes', Rule::in(['cash', 'bank'])]`
    - `category_id`: `['sometimes', 'uuid', TenantRules::exists('assoc_expense_categories')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->recordFivePerMilleExpense()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$request->filled('category_id') || ExpenseCategory::query()->whereKey($request->string('category_id')->toString())->where('scope', ExpenseCategory::FivePerMille)->doesntExist())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/five-per-mille/{id}/report`

- **Route Name**: `api.v1.associations.five-per-mille.report`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@fivePerMilleReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->fundraising->fivePerMilleReport(FivePerMilleAllocation::query()->findOrFail($id)), 'meta' => ['categories_configured_by_company' => true, 'official_form_not_reproduced' => true]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fundraising->fivePerMilleReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/guardians/{id}`

- **Route Name**: `api.v1.associations.guardians.destroy`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/instalments`

- **Route Name**: `api.v1.associations.instalments.index`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@instalments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `due_before`
  - `member_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'assignment'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/instalments/{id}/payment-link`

- **Route Name**: `api.v1.associations.instalments.payment-link`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@paymentLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['url' => $result['url'], 'reference' => $result['link']->provider_reference, 'amount' => $result['link']->amount, 'expires_at' => $result['link']->expires_at]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'assignment'`
- **Service / Action Calls**: `$this->paymentLinks->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/instalments/{id}/payments`

- **Route Name**: `api.v1.associations.instalments.payments`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordPaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'regex:/^\d{1,10}(\.\d{1,2})?$/']`
    - `paid_on`: `['required', 'date', 'before_or_equal:today']`
    - `method`: `['required', Rule::enum(PaymentMethod::class)]`
    - `reference`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `receipt_kind`: `['sometimes', 'nullable', Rule::enum(ReceiptKind::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->payments->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/lex398/entries`

- **Route Name**: `api.v1.associations.lex398.entries.store`
- **Action**: `Modules\Associations\Http\Controllers\Lex398Controller@record`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordLex398EntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_date`: `['required', 'date']`
    - `document_number`: `['required', 'string', 'max:60']`
    - `counterparty`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `taxable_amount`: `['required', $amount]`
    - `vat_rate`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100']`
    - `vat_amount`: `['sometimes', $amount]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lex398->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/lex398/{year}/monitor`

- **Route Name**: `api.v1.associations.lex398.monitor`
- **Action**: `Modules\Associations\Http\Controllers\Lex398Controller@monitor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->lex398->monitor((int) $year)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lex398->monitor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/lex398/{year}/register`

- **Route Name**: `api.v1.associations.lex398.register`
- **Action**: `Modules\Associations\Http\Controllers\Lex398Controller@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lex398->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/lex398/{year}/register/csv`

- **Route Name**: `api.v1.associations.lex398.register.csv`
- **Action**: `Modules\Associations\Http\Controllers\Lex398Controller@csv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lex398->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/lex398/{year}/sync-invoices`

- **Route Name**: `api.v1.associations.lex398.sync`
- **Action**: `Modules\Associations\Http\Controllers\Lex398Controller@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['added' => $this->lex398->syncInvoices((int) $year, $this->actorId($request))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lex398->syncInvoices()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/meeting-attachments/{id}/download`

- **Route Name**: `api.v1.associations.meeting-attachments.download`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@downloadAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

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

### `DELETE /api/v1/associations/meeting-participants/{id}`

- **Route Name**: `api.v1.associations.meeting-participants.destroy`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@removeParticipant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'meeting'`
- **Service / Action Calls**: `$this->meetings->removeParticipant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/meeting-participants/{id}/proxy`

- **Route Name**: `api.v1.associations.meeting-participants.proxy.destroy`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@revokeProxy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->revokeProxy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/meetings`

- **Route Name**: `api.v1.associations.meetings.index`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `body`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings`

- **Route Name**: `api.v1.associations.meetings.store`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveMeetingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `body`: `[$required, Rule::enum(MeetingBody::class)]`
    - `body_name`: `['sometimes', 'nullable', 'string', 'max:255', 'required_if:body,other']`
    - `title`: `[$required, 'string', 'max:255']`
    - `subject`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `scheduled_at`: `['sometimes', 'nullable', 'date']`
    - `second_call_at`: `['sometimes', 'nullable', 'date', 'after:scheduled_at']`
    - `location`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `online_url`: `['sometimes', 'nullable', 'url', 'max:500']`
    - `first_call_quorum_percent`: `$percent`
    - `second_call_quorum_percent`: `$percent`
    - `proxies_allowed`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/meetings/{id}`

- **Route Name**: `api.v1.associations.meetings.show`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['agendaItems', 'attachments', 'participants.member.contact:id,first_name,last_name']`
- **Service / Action Calls**: `$this->meetings->quorum()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/meetings/{id}`

- **Route Name**: `api.v1.associations.meetings.update`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveMeetingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `body`: `[$required, Rule::enum(MeetingBody::class)]`
    - `body_name`: `['sometimes', 'nullable', 'string', 'max:255', 'required_if:body,other']`
    - `title`: `[$required, 'string', 'max:255']`
    - `subject`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `scheduled_at`: `['sometimes', 'nullable', 'date']`
    - `second_call_at`: `['sometimes', 'nullable', 'date', 'after:scheduled_at']`
    - `location`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `online_url`: `['sometimes', 'nullable', 'url', 'max:500']`
    - `first_call_quorum_percent`: `$percent`
    - `second_call_quorum_percent`: `$percent`
    - `proxies_allowed`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/meetings/{id}`

- **Route Name**: `api.v1.associations.meetings.destroy`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($meeting->status !== MeetingStatus::Draft || MeetingAgendaItem::query()->where('meeting_id', $id)->whereNotNull('application_id')->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/agenda-items`

- **Route Name**: `api.v1.associations.meetings.agenda-items.store`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@addAgendaItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreAgendaItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->addAgendaItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/attachments`

- **Route Name**: `api.v1.associations.meetings.attachments.store`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@attach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreFileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('associations.upload_max_kilobytes'), 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,xlsx,ods,txt']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->attach()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/attendance`

- **Route Name**: `api.v1.associations.meetings.attendance`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@attendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MeetingAttendanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entries`: `['required', 'array', 'min:1', 'max:5000']`
    - `entries.*.participant_id`: `['required', 'uuid', TenantRules::exists('assoc_meeting_participants')]`
    - `entries.*.attendance`: `['required', Rule::enum(AttendanceStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->meetings->quorum($meeting)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->recordAttendance()`, `$this->meetings->quorum()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/ballots`

- **Route Name**: `api.v1.associations.meetings.ballots.store`
- **Action**: `Modules\Associations\Http\Controllers\BallotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreBallotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `question`: `['required', 'string', 'max:500']`
    - `options`: `['sometimes', 'array', 'min:2', 'max:20']`
    - `options.*`: `['string', 'max:100', 'distinct']`
    - `is_secret`: `['sometimes', 'boolean']`
    - `majority_rule`: `['sometimes', Rule::enum(MajorityRule::class)]`
    - `qualified_percent`: `['required_if:majority_rule,qualified', 'nullable', 'numeric', 'gt:0', 'max:100']`
    - `agenda_item_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_meeting_agenda_items')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ballots->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/cancel`

- **Route Name**: `api.v1.associations.meetings.cancel`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/close`

- **Route Name**: `api.v1.associations.meetings.close`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/meetings/{id}/deliveries`

- **Route Name**: `api.v1.associations.meetings.deliveries`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@deliveries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/hold`

- **Route Name**: `api.v1.associations.meetings.hold`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@hold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\HoldMeetingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `call`: `['required', Rule::in(['first', 'second'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->hold()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/meetings/{id}/letter`

- **Route Name**: `api.v1.associations.meetings.letter`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@letter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `participant_ids`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->letters()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/minutes`

- **Route Name**: `api.v1.associations.meetings.minutes.store`
- **Action**: `Modules\Associations\Http\Controllers\MinutesController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'agendaItems'`
- **Service / Action Calls**: `$this->minutes->draft()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/notices`

- **Route Name**: `api.v1.associations.meetings.notices`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@sendNotice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SendDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::enum(DeliveryChannel::class)->except([DeliveryChannel::Letter])]`
    - `mode`: `['required', Rule::enum(DeliveryMode::class)]`
    - `member_ids`: `['required_if:mode,selected', 'array', 'max:5000']`
    - `member_ids.*`: `['uuid', TenantRules::exists('assoc_members')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'agendaItems'`
- **Service / Action Calls**: `$this->meetings->sendNotice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/participants`

- **Route Name**: `api.v1.associations.meetings.participants.store`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@addParticipants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\AddParticipantsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source`: `['required', Rule::in(['members', 'board', 'registry_type', 'selected'])]`
    - `member_ids`: `['required_if:source,selected', 'array', 'max:5000']`
    - `member_ids.*`: `['uuid', TenantRules::exists('assoc_members')]`
    - `registry_type_id`: `['required_if:source,registry_type', 'nullable', 'uuid', TenantRules::exists('assoc_registry_types')]`
    - `social_role_ids`: `['sometimes', 'array', 'max:100']`
    - `social_role_ids.*`: `['uuid', TenantRules::exists('assoc_social_roles')]`
    - `eligible`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['added' => $this->meetings->addParticipants(Meeting::query()->findOrFail($id), $request->validated())]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->addParticipants()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/meetings/{id}/proxies`

- **Route Name**: `api.v1.associations.meetings.proxies`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@grantProxy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\GrantProxyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `grantor_participant_id`: `['required', 'uuid', TenantRules::exists('assoc_meeting_participants')]`
    - `holder_participant_id`: `['required', 'uuid', 'different:grantor_participant_id', TenantRules::exists('assoc_meeting_participants')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->grantProxy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/meetings/{id}/quorum`

- **Route Name**: `api.v1.associations.meetings.quorum`
- **Action**: `Modules\Associations\Http\Controllers\MeetingController@quorum`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `call`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->meetings->quorum(Meeting::query()->findOrFail($id), in_array($call, ['first', 'second'], true) ? $call : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->meetings->quorum()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/member-documents/expiring`

- **Route Name**: `api.v1.associations.member-documents.expiring`
- **Action**: `Modules\Associations\Http\Controllers\MemberDocumentController@expiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `days` (default: `30`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Member::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/member-documents/{id}`

- **Route Name**: `api.v1.associations.member-documents.destroy`
- **Action**: `Modules\Associations\Http\Controllers\MemberDocumentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $document`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/member-documents/{id}/download`

- **Route Name**: `api.v1.associations.member-documents.download`
- **Action**: `Modules\Associations\Http\Controllers\MemberDocumentController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $document`
- **Service / Action Calls**: `$this->files->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members`

- **Route Name**: `api.v1.associations.members.index`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\MemberResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `family_id`: `$this->family_id`
  - `status`: `$this->status`
  - `first_name`: `$this->contact?->first_name`
  - `last_name`: `$this->contact?->last_name`
  - `company_name`: `$this->contact?->company_name`
  - `email`: `$this->contact?->email`
  - `phone`: `$this->contact?->phone`
  - `joined_on`: `$this->joined_on?->toDateString()`
  - `left_on`: `$this->left_on?->toDateString()`
  - `is_minor`: `$this->isMinor()`
  - `birth_date`: `$this->birth_date`
  - `birth_place`: `$this->birth_place`
  - `gender`: `$this->gender`
  - `tax_code`: `$this->tax_code`
  - `identity_document`: `$this->when($canManage, $this->identity_document)`
  - `custom_fields`: `$this->custom_fields ?? []`
  - `internal_notes`: `$this->when($canManage, $this->internal_notes)`
  - `emergency_contact`: `$this->when($canManage, $this->emergency_contact)`
  - `health_notes`: `$this->when($canSeeHealth, $this->health_notes)`
  - `allergies`: `$this->when($canSeeHealth, $this->allergies)`
  - `registry_assignments`: `$this->whenLoaded('registryAssignments')`
  - `social_roles`: `$this->whenLoaded('socialRoles')`
  - `memberships`: `$this->whenLoaded('memberships')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Member::class`
- **Eager Loading (`with`/`load`)**: `'contact'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members`

- **Route Name**: `api.v1.associations.members.store`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `$isCreation ? ['sometimes', 'nullable', 'uuid', TenantRules::exists('contacts')] : ['prohibited']`
    - `first_name`: `[...$needsName, 'nullable', 'string', 'max:255']`
    - `last_name`: `[...$needsName, 'nullable', 'string', 'max:255']`
    - `company_name`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `email`: `['sometimes', 'nullable', 'email:rfc', 'max:255']`
    - `phone`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `status`: `['sometimes', Rule::enum(MemberStatus::class)]`
    - `family_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_families')]`
    - `joined_on`: `['sometimes', 'nullable', 'date']`
    - `left_on`: `['sometimes', 'nullable', 'date']`
    - `birth_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'before:today']`
    - `birth_place`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `gender`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `tax_code`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `identity_document`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `health_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `allergies`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `emergency_contact`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `internal_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `custom_fields`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\MemberResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `family_id`: `$this->family_id`
  - `status`: `$this->status`
  - `first_name`: `$this->contact?->first_name`
  - `last_name`: `$this->contact?->last_name`
  - `company_name`: `$this->contact?->company_name`
  - `email`: `$this->contact?->email`
  - `phone`: `$this->contact?->phone`
  - `joined_on`: `$this->joined_on?->toDateString()`
  - `left_on`: `$this->left_on?->toDateString()`
  - `is_minor`: `$this->isMinor()`
  - `birth_date`: `$this->birth_date`
  - `birth_place`: `$this->birth_place`
  - `gender`: `$this->gender`
  - `tax_code`: `$this->tax_code`
  - `identity_document`: `$this->when($canManage, $this->identity_document)`
  - `custom_fields`: `$this->custom_fields ?? []`
  - `internal_notes`: `$this->when($canManage, $this->internal_notes)`
  - `emergency_contact`: `$this->when($canManage, $this->emergency_contact)`
  - `health_notes`: `$this->when($canSeeHealth, $this->health_notes)`
  - `allergies`: `$this->when($canSeeHealth, $this->allergies)`
  - `registry_assignments`: `$this->whenLoaded('registryAssignments')`
  - `social_roles`: `$this->whenLoaded('socialRoles')`
  - `memberships`: `$this->whenLoaded('memberships')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Member::class`
- **Service / Action Calls**: `$this->registry->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members/export`

- **Route Name**: `api.v1.associations.members.export`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exports->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members/{id}`

- **Route Name**: `api.v1.associations.members.show`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\MemberResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `family_id`: `$this->family_id`
  - `status`: `$this->status`
  - `first_name`: `$this->contact?->first_name`
  - `last_name`: `$this->contact?->last_name`
  - `company_name`: `$this->contact?->company_name`
  - `email`: `$this->contact?->email`
  - `phone`: `$this->contact?->phone`
  - `joined_on`: `$this->joined_on?->toDateString()`
  - `left_on`: `$this->left_on?->toDateString()`
  - `is_minor`: `$this->isMinor()`
  - `birth_date`: `$this->birth_date`
  - `birth_place`: `$this->birth_place`
  - `gender`: `$this->gender`
  - `tax_code`: `$this->tax_code`
  - `identity_document`: `$this->when($canManage, $this->identity_document)`
  - `custom_fields`: `$this->custom_fields ?? []`
  - `internal_notes`: `$this->when($canManage, $this->internal_notes)`
  - `emergency_contact`: `$this->when($canManage, $this->emergency_contact)`
  - `health_notes`: `$this->when($canSeeHealth, $this->health_notes)`
  - `allergies`: `$this->when($canSeeHealth, $this->allergies)`
  - `registry_assignments`: `$this->whenLoaded('registryAssignments')`
  - `social_roles`: `$this->whenLoaded('socialRoles')`
  - `memberships`: `$this->whenLoaded('memberships')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $member`
- **Eager Loading (`with`/`load`)**: `['contact', 'registryAssignments.registryType', 'registryAssignments.year', 'socialRoles.socialRole', 'memberships']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/members/{id}`

- **Route Name**: `api.v1.associations.members.update`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `$isCreation ? ['sometimes', 'nullable', 'uuid', TenantRules::exists('contacts')] : ['prohibited']`
    - `first_name`: `[...$needsName, 'nullable', 'string', 'max:255']`
    - `last_name`: `[...$needsName, 'nullable', 'string', 'max:255']`
    - `company_name`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `email`: `['sometimes', 'nullable', 'email:rfc', 'max:255']`
    - `phone`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `status`: `['sometimes', Rule::enum(MemberStatus::class)]`
    - `family_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_families')]`
    - `joined_on`: `['sometimes', 'nullable', 'date']`
    - `left_on`: `['sometimes', 'nullable', 'date']`
    - `birth_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'before:today']`
    - `birth_place`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `gender`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `tax_code`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `identity_document`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `health_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `allergies`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `emergency_contact`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `internal_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `custom_fields`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\MemberResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `family_id`: `$this->family_id`
  - `status`: `$this->status`
  - `first_name`: `$this->contact?->first_name`
  - `last_name`: `$this->contact?->last_name`
  - `company_name`: `$this->contact?->company_name`
  - `email`: `$this->contact?->email`
  - `phone`: `$this->contact?->phone`
  - `joined_on`: `$this->joined_on?->toDateString()`
  - `left_on`: `$this->left_on?->toDateString()`
  - `is_minor`: `$this->isMinor()`
  - `birth_date`: `$this->birth_date`
  - `birth_place`: `$this->birth_place`
  - `gender`: `$this->gender`
  - `tax_code`: `$this->tax_code`
  - `identity_document`: `$this->when($canManage, $this->identity_document)`
  - `custom_fields`: `$this->custom_fields ?? []`
  - `internal_notes`: `$this->when($canManage, $this->internal_notes)`
  - `emergency_contact`: `$this->when($canManage, $this->emergency_contact)`
  - `health_notes`: `$this->when($canSeeHealth, $this->health_notes)`
  - `allergies`: `$this->when($canSeeHealth, $this->allergies)`
  - `registry_assignments`: `$this->whenLoaded('registryAssignments')`
  - `social_roles`: `$this->whenLoaded('socialRoles')`
  - `memberships`: `$this->whenLoaded('memberships')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Eager Loading (`with`/`load`)**: `'contact'`
- **Service / Action Calls**: `$this->registry->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/members/{id}`

- **Route Name**: `api.v1.associations.members.destroy`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $member`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members/{id}/authorizations`

- **Route Name**: `api.v1.associations.members.authorizations.index`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@authorizations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $member`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/authorizations`

- **Route Name**: `api.v1.associations.members.authorizations.store`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@requestAuthorization`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreAuthorizationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `body`: `['required', 'string', 'max:20000']`
    - `valid_until`: `['sometimes', 'nullable', 'date', 'after:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Service / Action Calls**: `$this->guardians->requestAuthorization()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/badges`

- **Route Name**: `api.v1.associations.members.badges`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@registerBadge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RegisterBadgeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `uid`: `['required', 'string', 'min:4', 'max:128']`
    - `expires_at`: `['sometimes', 'nullable', 'date', 'after:now']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Service / Action Calls**: `$this->credentials->registerBadge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members/{id}/certificates`

- **Route Name**: `api.v1.associations.members.certificates.index`
- **Action**: `Modules\Associations\Http\Controllers\CertificateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `member_id`: `$this->member_id`
  - `member_name`: `$this->relationLoaded('member') ? $this->member->displayName() : null`
  - `discipline_id`: `$this->discipline_id`
  - `kind`: `$this->kind`
  - `issued_on`: `$this->issued_on?->toDateString()`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `is_expired`: `$this->expires_on->isPast() && !$this->expires_on->isToday()`
  - `has_file`: `$this->path !== null`
  - `physician`: `$this->physician`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/certificates`

- **Route Name**: `api.v1.associations.members.certificates.store`
- **Action**: `Modules\Associations\Http\Controllers\CertificateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::enum(CertificateKind::class)]`
    - `discipline_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_disciplines')]`
    - `issued_on`: `['sometimes', 'nullable', 'date']`
    - `expires_on`: `['required', 'date']`
    - `physician`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `file`: `['sometimes', 'nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:' . config('associations.upload_max_kilobytes')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `member_id`: `$this->member_id`
  - `member_name`: `$this->relationLoaded('member') ? $this->member->displayName() : null`
  - `discipline_id`: `$this->discipline_id`
  - `kind`: `$this->kind`
  - `issued_on`: `$this->issued_on?->toDateString()`
  - `expires_on`: `$this->expires_on->toDateString()`
  - `is_expired`: `$this->expires_on->isPast() && !$this->expires_on->isToday()`
  - `has_file`: `$this->path !== null`
  - `physician`: `$this->physician`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certificates->store()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members/{id}/documents`

- **Route Name**: `api.v1.associations.members.documents.index`
- **Action**: `Modules\Associations\Http\Controllers\MemberDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $member`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/documents`

- **Route Name**: `api.v1.associations.members.documents.store`
- **Action**: `Modules\Associations\Http\Controllers\MemberDocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreMemberDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:' . config('associations.upload_max_kilobytes')]`
    - `title`: `['required', 'string', 'max:255']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `expires_on`: `['sometimes', 'nullable', 'date']`
    - `visible_to_member`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Service / Action Calls**: `$this->registry->addDocument()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members/{id}/fee-standing`

- **Route Name**: `api.v1.associations.members.fee-standing`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@standing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `course_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['standing' => $standing, 'color' => $standing->color()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->standings->of()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/members/{id}/guardians`

- **Route Name**: `api.v1.associations.members.guardians.index`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $member`
- **Eager Loading (`with`/`load`)**: `'guardian'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/guardians`

- **Route Name**: `api.v1.associations.members.guardians.store`
- **Action**: `Modules\Associations\Http\Controllers\GuardianController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\LinkGuardianRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('contacts')]`
    - `first_name`: `['required_without:contact_id', 'nullable', 'string', 'max:255']`
    - `last_name`: `['required_without:contact_id', 'nullable', 'string', 'max:255']`
    - `email`: `['sometimes', 'nullable', 'email:rfc', 'max:255']`
    - `phone`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `relationship`: `['sometimes', 'string', 'max:50']`
    - `is_primary`: `['sometimes', 'boolean']`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Service / Action Calls**: `$this->guardians->link()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/qr`

- **Route Name**: `api.v1.associations.members.qr`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@reissueQr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['credential_id' => $credential->id, 'expires_at' => $credential->expires_at]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Service / Action Calls**: `$this->credentials->issueQr()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/registry-types`

- **Route Name**: `api.v1.associations.members.registry-types`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@assignType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\AssignRegistryTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `registry_type_id`: `['required', 'uuid', TenantRules::exists('assoc_registry_types')]`
    - `year_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_years')]`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Service / Action Calls**: `$this->registry->assignType()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/members/{id}/social-roles`

- **Route Name**: `api.v1.associations.members.social-roles`
- **Action**: `Modules\Associations\Http\Controllers\MemberController@assignRole`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\AssignSocialRoleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `social_role_id`: `['required', 'uuid', TenantRules::exists('assoc_social_roles')]`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $member`
- **Service / Action Calls**: `$this->registry->assignRole()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/memberships`

- **Route Name**: `api.v1.associations.memberships.index`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `year_id`
  - `status`
  - `member_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Membership::class`
- **Eager Loading (`with`/`load`)**: `'membershipType'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/memberships`

- **Route Name**: `api.v1.associations.memberships.store`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `activate`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreMembershipRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_id`: `['required', 'uuid', TenantRules::exists('assoc_members')]`
    - `year_id`: `['required', 'uuid', TenantRules::exists('assoc_years')]`
    - `membership_type_id`: `['required', 'uuid', TenantRules::exists('assoc_membership_types')]`
    - `activate`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Membership::class`
- **Service / Action Calls**: `$this->memberships->request()`, `$this->memberships->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/memberships/{id}`

- **Route Name**: `api.v1.associations.memberships.show`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $membership`
- **Eager Loading (`with`/`load`)**: `['membershipType', 'year']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/memberships/{id}/activate`

- **Route Name**: `api.v1.associations.memberships.activate`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $membership`
- **Service / Action Calls**: `$this->memberships->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/memberships/{id}/card`

- **Route Name**: `api.v1.associations.memberships.card`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@card`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $membership`
- **Eager Loading (`with`/`load`)**: `['member.contact', 'year', 'membershipType']`
- **Service / Action Calls**: `$this->cards->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/memberships/{id}/cease`

- **Route Name**: `api.v1.associations.memberships.cease`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@cease`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MembershipReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $membership`
- **Eager Loading (`with`/`load`)**: `'member'`
- **Service / Action Calls**: `$this->memberships->cease()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/memberships/{id}/renew`

- **Route Name**: `api.v1.associations.memberships.renew`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `activate` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RenewMembershipRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year_id`: `['required', 'uuid', TenantRules::exists('assoc_years')]`
    - `membership_type_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_membership_types')]`
    - `activate`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $membership`
- **Eager Loading (`with`/`load`)**: `['year', 'membershipType']`
- **Service / Action Calls**: `$this->memberships->renew()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/memberships/{id}/suspend`

- **Route Name**: `api.v1.associations.memberships.suspend`
- **Action**: `Modules\Associations\Http\Controllers\MembershipController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MembershipReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $membership`
- **Eager Loading (`with`/`load`)**: `'member'`
- **Service / Action Calls**: `$this->memberships->suspend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/minutes/{id}`

- **Route Name**: `api.v1.associations.minutes.show`
- **Action**: `Modules\Associations\Http\Controllers\MinutesController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/minutes/{id}`

- **Route Name**: `api.v1.associations.minutes.update`
- **Action**: `Modules\Associations\Http\Controllers\MinutesController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\UpdateMinutesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['sometimes', 'string', 'max:255']`
    - `body`: `['sometimes', 'string', 'max:200000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->minutes->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/minutes/{id}/approve`

- **Route Name**: `api.v1.associations.minutes.approve`
- **Action**: `Modules\Associations\Http\Controllers\MinutesController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->minutes->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/minutes/{id}/deliveries`

- **Route Name**: `api.v1.associations.minutes.deliveries`
- **Action**: `Modules\Associations\Http\Controllers\MinutesController@deliveries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/minutes/{id}/distribute`

- **Route Name**: `api.v1.associations.minutes.distribute`
- **Action**: `Modules\Associations\Http\Controllers\MinutesController@distribute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SendDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::enum(DeliveryChannel::class)->except([DeliveryChannel::Letter])]`
    - `mode`: `['required', Rule::enum(DeliveryMode::class)]`
    - `member_ids`: `['required_if:mode,selected', 'array', 'max:5000']`
    - `member_ids.*`: `['uuid', TenantRules::exists('assoc_members')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'meeting'`
- **Service / Action Calls**: `$this->minutes->distribute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/minutes/{id}/pdf`

- **Route Name**: `api.v1.associations.minutes.pdf`
- **Action**: `Modules\Associations\Http\Controllers\MinutesController@printable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'meeting'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/network/affiliates`

- **Route Name**: `api.v1.associations.network.affiliates.request`
- **Action**: `Modules\Associations\Http\Controllers\NetworkController@requestAffiliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RequestAffiliationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `affiliation_code`: `['required', 'string', 'size:32']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['status' => $link->status, 'requested_at' => $link->requested_at]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->network->requestAffiliation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/network/code`

- **Route Name**: `api.v1.associations.network.code`
- **Action**: `Modules\Associations\Http\Controllers\NetworkController@code`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['affiliation_code' => $this->network->affiliationCode()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->network->affiliationCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/network/consents`

- **Route Name**: `api.v1.associations.network.consents.index`
- **Action**: `Modules\Associations\Http\Controllers\NetworkController@consents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'parent:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/network/consents/{id}/grant`

- **Route Name**: `api.v1.associations.network.consents.grant`
- **Action**: `Modules\Associations\Http\Controllers\NetworkController@grant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->network->grantConsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/network/consents/{id}/withdraw`

- **Route Name**: `api.v1.associations.network.consents.withdraw`
- **Action**: `Modules\Associations\Http\Controllers\NetworkController@withdraw`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->network->withdrawConsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/network/figures`

- **Route Name**: `api.v1.associations.network.figures`
- **Action**: `Modules\Associations\Http\Controllers\NetworkController@figures`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->network->figures()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->network->figures()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/network/statements/{year}`

- **Route Name**: `api.v1.associations.network.statements`
- **Action**: `Modules\Associations\Http\Controllers\NetworkController@statements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->network->statements((int) $year)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->network->statements()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/ade-donations/{year}`

- **Route Name**: `api.v1.associations.nonprofit.ade-donations`
- **Action**: `Modules\Associations\Http\Controllers\DonorCertificateController@ade`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ade->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/certificates`

- **Route Name**: `api.v1.associations.nonprofit.certificates.index`
- **Action**: `Modules\Associations\Http\Controllers\DonorCertificateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `year`
  - `donor_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/certificates`

- **Route Name**: `api.v1.associations.nonprofit.certificates.store`
- **Action**: `Modules\Associations\Http\Controllers\DonorCertificateController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\GenerateCertificatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `donor_ids`: `['sometimes', 'nullable', 'array', 'max:1000']`
    - `donor_ids.*`: `['uuid', TenantRules::exists('assoc_donors')]`
    - `issued_on`: `['sometimes', 'date', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certificates->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/certificates/preview`

- **Route Name**: `api.v1.associations.nonprofit.certificates.preview`
- **Action**: `Modules\Associations\Http\Controllers\DonorCertificateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year` (default: `(int`)
  - `donor_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->certificates->preview($request->integer('year', (int) now()->year), $request->filled('donor_id') ? $request->string('donor_id')->toString() : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certificates->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/certificates/{id}/cancel`

- **Route Name**: `api.v1.associations.nonprofit.certificates.cancel`
- **Action**: `Modules\Associations\Http\Controllers\DonorCertificateController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certificates->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/certificates/{id}/pdf`

- **Route Name**: `api.v1.associations.nonprofit.certificates.pdf`
- **Action**: `Modules\Associations\Http\Controllers\DonorCertificateController@printCertificate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certificates->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/dashboard`

- **Route Name**: `api.v1.associations.nonprofit.dashboard`
- **Action**: `Modules\Associations\Http\Controllers\NonProfitController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year` (default: `(int`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->queries->dashboard($request->integer('year', (int) now()->year))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->dashboard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/defaults`

- **Route Name**: `api.v1.associations.nonprofit.defaults`
- **Action**: `Modules\Associations\Http\Controllers\NonProfitController@applyDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ApplyNonProfitDefaultsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amounts`: `['sometimes', 'array:' . implode(',', array_keys(NonProfitDefaultsService::Categories))]`
    - `amounts.*`: `['regex:/^\d{1,10}(\.\d{1,2})?$/']`
    - `family_discount_percentage`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:100']`
    - `fund_templates`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->defaults->apply($request->validated())], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->defaults->apply()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/donation-slip`

- **Route Name**: `api.v1.associations.nonprofit.donation-slip`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@donationSlip`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `message` (default: `(string`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notices->openAmountSlip()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/fee-campaigns`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.index`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `fiscal_year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/fee-campaigns`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.store`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreFeeCampaignRequest`
  - **Regole**:
    - `campaign_name`: `['required', 'string', 'max:255']`
    - `billing_date`: `['required', 'date']`
    - `due_date`: `['required', 'date', 'after_or_equal:billing_date']`
    - `payment_channel`: `['sometimes', 'nullable', Rule::enum(FeeChannel::class)]`
    - `include_open_amount_donation_slip`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/fee-campaigns/preview`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.preview`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\PreviewFeeCampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `due_date`: `['required', 'date']`
    - `membership_type_ids`: `['sometimes', 'nullable', 'array', 'max:100']`
    - `membership_type_ids.*`: `['uuid', TenantRules::exists('assoc_membership_types')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $rows, 'meta' => ['members' => count($rows), 'total' => array_reduce($rows, static fn(string $total, array $row): string => bcadd($total, (string) $row['final_amount'], 2), '0.00')]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/fee-campaigns/{id}`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.show`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->campaigns->summary(FeeCampaign::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/fee-campaigns/{id}/items`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.items`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@items`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->queries->campaignItems(FeeCampaign::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->campaignItems()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/fee-campaigns/{id}/items/{item}/notice`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.notice`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@notice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`, `item`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notices->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/fee-campaigns/{id}/notices`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.notices`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@notices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notices->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/fee-campaigns/{id}/retry`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.retry`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->process()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/fee-campaigns/{id}/start`

- **Route Name**: `api.v1.associations.nonprofit.fee-campaigns.start`
- **Action**: `Modules\Associations\Http\Controllers\FeeCampaignController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/fund-balances`

- **Route Name**: `api.v1.associations.nonprofit.funds.balances`
- **Action**: `Modules\Associations\Http\Controllers\FundProjectController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->funds->balances($request->filled('year') ? $request->integer('year') : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->funds->balances()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/funds`

- **Route Name**: `api.v1.associations.nonprofit.funds.index`
- **Action**: `Modules\Associations\Http\Controllers\FundProjectController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/funds`

- **Route Name**: `api.v1.associations.nonprofit.funds.store`
- **Action**: `Modules\Associations\Http\Controllers\FundProjectController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveFundProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$create ? 'required' : 'sometimes', 'string', 'max:50', 'regex:/^[A-Za-z0-9_.-]+$/', TenantRules::unique('assoc_fund_projects', 'code', $create ? null : (string) $id)]`
    - `name`: `[$create ? 'required' : 'sometimes', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `fund_type`: `[$create ? 'required' : 'sometimes', Rule::enum(FundType::class)]`
    - `target_amount`: `['sometimes', 'nullable', 'regex:/^\d{1,12}(\.\d{1,2})?$/']`
    - `starts_on`: `['sometimes', 'nullable', 'date']`
    - `ends_on`: `['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->funds->createFund()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/nonprofit/funds/{id}`

- **Route Name**: `api.v1.associations.nonprofit.funds.update`
- **Action**: `Modules\Associations\Http\Controllers\FundProjectController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveFundProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$create ? 'required' : 'sometimes', 'string', 'max:50', 'regex:/^[A-Za-z0-9_.-]+$/', TenantRules::unique('assoc_fund_projects', 'code', $create ? null : (string) $id)]`
    - `name`: `[$create ? 'required' : 'sometimes', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `fund_type`: `[$create ? 'required' : 'sometimes', Rule::enum(FundType::class)]`
    - `target_amount`: `['sometimes', 'nullable', 'regex:/^\d{1,12}(\.\d{1,2})?$/']`
    - `starts_on`: `['sometimes', 'nullable', 'date']`
    - `ends_on`: `['sometimes', 'nullable', 'date', 'after_or_equal:starts_on']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/funds/{id}/movements`

- **Route Name**: `api.v1.associations.nonprofit.funds.movements.index`
- **Action**: `Modules\Associations\Http\Controllers\FundProjectController@movements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/nonprofit/funds/{id}/movements`

- **Route Name**: `api.v1.associations.nonprofit.funds.movements.store`
- **Action**: `Modules\Associations\Http\Controllers\FundProjectController@recordMovement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\FundMovementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `direction`: `['required', Rule::enum(FundDirection::class)]`
    - `amount`: `['required', 'regex:/^\d{1,12}(\.\d{1,2})?$/']`
    - `moved_on`: `['required', 'date', 'before_or_equal:today']`
    - `description`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->funds->recordMovement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/member-directory`

- **Route Name**: `api.v1.associations.nonprofit.member-directory`
- **Action**: `Modules\Associations\Http\Controllers\NonProfitController@directory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `search`
  - `status`
  - `membership_type_id`
  - `family_id`
  - `voting_rights`
  - `dues`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $page->items(), 'meta' => ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->memberDirectory()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/nonprofit/members/{id}/household`

- **Route Name**: `api.v1.associations.nonprofit.members.household`
- **Action**: `Modules\Associations\Http\Controllers\NonProfitController@household`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MemberHouseholdRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `family_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_families')]`
    - `is_household_head`: `['sometimes', 'boolean']`
    - `voting_rights`: `['sometimes', 'nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/statements/{year}/fer21`

- **Route Name**: `api.v1.associations.nonprofit.statements.fer21`
- **Action**: `Modules\Associations\Http\Controllers\NonProfitStatementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->fer21->statement($year)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fer21->statement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/statements/{year}/fer21/csv`

- **Route Name**: `api.v1.associations.nonprofit.statements.fer21.csv`
- **Action**: `Modules\Associations\Http\Controllers\NonProfitStatementController@csv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fer21->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/nonprofit/statements/{year}/fer21/pdf`

- **Route Name**: `api.v1.associations.nonprofit.statements.fer21.pdf`
- **Action**: `Modules\Associations\Http\Controllers\NonProfitStatementController@printStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fer21->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/activities`

- **Route Name**: `api.v1.associations.privacy.activities.index`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@activities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `current`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/activities`

- **Route Name**: `api.v1.associations.privacy.activities.store`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@storeActivity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveProcessingActivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `data_subjects`: `$list($required)`
    - `data_subjects.*`: `['string', 'max:255']`
    - `data_categories`: `$list($required)`
    - `data_categories.*`: `['string', 'max:255']`
    - `special_categories`: `['sometimes', 'boolean']`
    - `purposes`: `$list($required)`
    - `purposes.*`: `['string', 'max:500']`
    - `legal_bases`: `$list($required)`
    - `legal_bases.*`: `['string', Rule::in(ProcessingActivity::LegalBases)]`
    - `collection_methods`: `['sometimes', 'nullable', 'array', 'max:20']`
    - `collection_methods.*`: `['string', 'max:100']`
    - `storage`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `retention`: `[$required, 'string', 'max:500']`
    - `recipients`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `recipients.*`: `['string', 'max:255']`
    - `transfers_outside_eu`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `security_measures`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `end_of_processing`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->createActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/privacy/activities/{id}`

- **Route Name**: `api.v1.associations.privacy.activities.update`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@updateActivity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveProcessingActivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `data_subjects`: `$list($required)`
    - `data_subjects.*`: `['string', 'max:255']`
    - `data_categories`: `$list($required)`
    - `data_categories.*`: `['string', 'max:255']`
    - `special_categories`: `['sometimes', 'boolean']`
    - `purposes`: `$list($required)`
    - `purposes.*`: `['string', 'max:500']`
    - `legal_bases`: `$list($required)`
    - `legal_bases.*`: `['string', Rule::in(ProcessingActivity::LegalBases)]`
    - `collection_methods`: `['sometimes', 'nullable', 'array', 'max:20']`
    - `collection_methods.*`: `['string', 'max:100']`
    - `storage`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `retention`: `[$required, 'string', 'max:500']`
    - `recipients`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `recipients.*`: `['string', 'max:255']`
    - `transfers_outside_eu`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `security_measures`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `end_of_processing`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->updateActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/activities/{id}/finalize`

- **Route Name**: `api.v1.associations.privacy.activities.finalize`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@finalize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->finalize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/activities/{id}/notice`

- **Route Name**: `api.v1.associations.privacy.activities.notice`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@notice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->privacy->notice(ProcessingActivity::query()->findOrFail($id)), 'meta' => PrivacyService::TemplateMeta])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->notice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/activities/{id}/notice/pdf`

- **Route Name**: `api.v1.associations.privacy.activities.notice.pdf`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@noticePdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->noticePdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/activities/{id}/versions`

- **Route Name**: `api.v1.associations.privacy.activities.versions`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@newVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->newVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/consents`

- **Route Name**: `api.v1.associations.privacy.consents.index`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@consents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `member_id`
  - `activity_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/consents`

- **Route Name**: `api.v1.associations.privacy.consents.store`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@recordConsent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_id`: `['required_without:contact_id', 'nullable', 'uuid', TenantRules::exists('assoc_members')]`
    - `contact_id`: `['required_without:member_id', 'nullable', 'uuid', TenantRules::exists('contacts')]`
    - `activity_id`: `['required', 'uuid', TenantRules::exists('assoc_processing_activities')]`
    - `purpose`: `['required', 'string', 'max:500']`
    - `method`: `['required', Rule::in(['online_form', 'paper_form', 'email', 'member_area', 'other'])]`
    - `text_version`: `['required', 'string', 'max:100']`
    - `proof`: `['required', 'string', 'max:10000']`
    - `given_at`: `['sometimes', 'date', 'before_or_equal:now']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->recordConsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/consents/{id}/withdraw`

- **Route Name**: `api.v1.associations.privacy.consents.withdraw`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@withdrawConsent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->withdrawConsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/register`

- **Route Name**: `api.v1.associations.privacy.register`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->privacy->register(), 'meta' => PrivacyService::TemplateMeta])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/register/csv`

- **Route Name**: `api.v1.associations.privacy.register.csv`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@registerCsv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->registerCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/register/pdf`

- **Route Name**: `api.v1.associations.privacy.register.pdf`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@registerPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->registerPdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/requests`

- **Route Name**: `api.v1.associations.privacy.requests.index`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@requests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `overdue`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/requests`

- **Route Name**: `api.v1.associations.privacy.requests.store`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ReceiveDataSubjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::in(DataSubjectRequest::Kinds)]`
    - `member_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_members')]`
    - `requester_name`: `['required', 'string', 'max:255']`
    - `requester_contact`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `details`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `received_at`: `['sometimes', 'date', 'before_or_equal:now']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->receiveRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/requests/{id}/complete`

- **Route Name**: `api.v1.associations.privacy.requests.complete`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\OutcomeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `outcome`: `['required', 'string', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'member'`
- **Service / Action Calls**: `$this->privacy->completeRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/requests/{id}/erasure-preview`

- **Route Name**: `api.v1.associations.privacy.requests.erasure-preview`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@erasurePreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['kept' => $request->member === null ? [] : $erasure->holds($request->member)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'member'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/requests/{id}/export`

- **Route Name**: `api.v1.associations.privacy.requests.export`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`, `App\Http\Middleware\AuditSensitiveAccess:DataSubjectRequest,EXPORTED,dsar`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->privacy->exportMember($member, Gate::allows(AssociationCapability::Health->value))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->exportMember()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/requests/{id}/extend`

- **Route Name**: `api.v1.associations.privacy.requests.extend`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@extend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->extendRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/privacy/requests/{id}/reject`

- **Route Name**: `api.v1.associations.privacy.requests.reject`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\OutcomeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `outcome`: `['required', 'string', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->rejectRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/privacy/subjects/{id}/appointment`

- **Route Name**: `api.v1.associations.privacy.subjects.appointment`
- **Action**: `Modules\Associations\Http\Controllers\PrivacyController@appointment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacy->appointmentPdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/protocol`

- **Route Name**: `api.v1.associations.protocol.index`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@protocol`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/protocol`

- **Route Name**: `api.v1.associations.protocol.store`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreProtocolEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `direction`: `['required', Rule::in(['incoming', 'outgoing', 'internal'])]`
    - `registered_on`: `['sometimes', 'date']`
    - `document_date`: `['sometimes', 'nullable', 'date']`
    - `correspondent`: `['required', 'string', 'max:500']`
    - `subject`: `['required', 'string', 'max:500']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `meeting_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_meetings')]`
    - `file`: `['sometimes', 'file', 'max:' . (int) config('associations.upload_max_kilobytes'), 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,eml,msg,txt']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/protocol/{id}/cancel`

- **Route Name**: `api.v1.associations.protocol.cancel`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/protocol/{id}/download`

- **Route Name**: `api.v1.associations.protocol.download`
- **Action**: `Modules\Associations\Http\Controllers\LegalBookController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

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

### `GET|HEAD /api/v1/associations/receipts`

- **Route Name**: `api.v1.associations.receipts.index`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@listReceipts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `member_id`
  - `fiscal_year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/receipts/{id}/pdf`

- **Route Name**: `api.v1.associations.receipts.pdf`
- **Action**: `Modules\Associations\Http\Controllers\FeeController@receiptPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->receipts->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/registry-imports`

- **Route Name**: `api.v1.associations.registry-imports.preview`
- **Action**: `Modules\Associations\Http\Controllers\RegistryImportController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ImportRegistryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:csv,txt', 'max:' . config('associations.upload_max_kilobytes')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['id' => $batch->id, 'summary' => $batch->summary, 'rows' => $batch->rows]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->imports->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/registry-imports/{id}`

- **Route Name**: `api.v1.associations.registry-imports.show`
- **Action**: `Modules\Associations\Http\Controllers\RegistryImportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['id' => $batch->id, 'status' => $batch->status, 'summary' => $batch->summary, 'rows' => $batch->rows]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/registry-imports/{id}/commit`

- **Route Name**: `api.v1.associations.registry-imports.commit`
- **Action**: `Modules\Associations\Http\Controllers\RegistryImportController@commit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\CommitImportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `on_duplicate`: `['sometimes', Rule::in([RegistryImportService::OnDuplicateSkip, RegistryImportService::OnDuplicateUpdate])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->imports->commit($batch, (string) ($request->validated('on_duplicate') ?? RegistryImportService::OnDuplicateSkip))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->imports->commit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/reimbursement-attachments/{id}/download`

- **Route Name**: `api.v1.associations.reimbursement-attachments.download`
- **Action**: `Modules\Associations\Http\Controllers\ReimbursementController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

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

### `GET|HEAD /api/v1/associations/reimbursements`

- **Route Name**: `api.v1.associations.reimbursements.index`
- **Action**: `Modules\Associations\Http\Controllers\ReimbursementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `year`
  - `status`
  - `member_id`
  - `campaign_id`
  - `project_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['attachments', 'member.contact:id,first_name,last_name,company_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/reimbursements`

- **Route Name**: `api.v1.associations.reimbursements.store`
- **Action**: `Modules\Associations\Http\Controllers\ReimbursementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreReimbursementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_id`: `['required', 'uuid', TenantRules::exists('assoc_members')]`
    - `volunteer_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_volunteers')]`
    - `kind`: `['required', Rule::in([Reimbursement::Mileage, Reimbursement::Expense])]`
    - `incurred_on`: `['required', 'date']`
    - `description`: `['required', 'string', 'max:500']`
    - `vehicle`: `[$mileage, 'nullable', 'string', 'max:100']`
    - `plate`: `[$mileage, 'nullable', 'string', 'max:20']`
    - `distance_km`: `[$mileage, 'nullable', 'regex:/^\d{1,7}(\.\d{1,2})?$/']`
    - `unit_price`: `[$mileage, 'nullable', 'regex:/^\d{1,4}(\.\d{1,4})?$/']`
    - `amount`: `['required_if:kind,' . Reimbursement::Expense, 'nullable', 'regex:/^\d{1,10}(\.\d{1,2})?$/']`
    - `project_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('projects')]`
    - `campaign_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_campaigns')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('cost_centers')]`
    - `expense_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reimbursements->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/reimbursements/{id}/attachments`

- **Route Name**: `api.v1.associations.reimbursements.attachments.store`
- **Action**: `Modules\Associations\Http\Controllers\ReimbursementController@attach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreFileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('associations.upload_max_kilobytes'), 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,xlsx,ods,txt']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reimbursements->attach()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/reimbursements/{id}/decision`

- **Route Name**: `api.v1.associations.reimbursements.decision`
- **Action**: `Modules\Associations\Http\Controllers\ReimbursementController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `approved`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\DecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `approved`: `['required', 'boolean']`
    - `reason`: `['required_if:approved,false', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reimbursements->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/reimbursements/{id}/pay`

- **Route Name**: `api.v1.associations.reimbursements.pay`
- **Action**: `Modules\Associations\Http\Controllers\ReimbursementController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\PaymentDetailsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_on`: `['required', 'date']`
    - `payment_method`: `['required', Rule::in(['cash', 'bank'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'campaign'`
- **Service / Action Calls**: `$this->reimbursements->pay()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sections/{year}/report`

- **Route Name**: `api.v1.associations.sections.report`
- **Action**: `Modules\Associations\Http\Controllers\SectionController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $sections->report((int) $year)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/settings`

- **Route Name**: `api.v1.associations.settings.show`
- **Action**: `Modules\Associations\Http\Controllers\SettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/settings`

- **Route Name**: `api.v1.associations.settings.update`
- **Action**: `Modules\Associations\Http\Controllers\SettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\UpdateSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `card_prefix`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `card_padding`: `['sometimes', 'integer', 'min:1', 'max:12']`
    - `receipt_prefix`: `['sometimes', 'string', 'max:20']`
    - `default_receipt_kind`: `['sometimes', Rule::enum(ReceiptKind::class)]`
    - `fee_reminder_days`: `['sometimes', 'array', 'max:10']`
    - `fee_reminder_days.*`: `['integer', 'min:0', 'max:365']`
    - `renewal_reminder_days`: `['sometimes', 'array', 'max:10']`
    - `renewal_reminder_days.*`: `['integer', 'min:0', 'max:365']`
    - `certificate_alert_days`: `['sometimes', 'integer', 'min:1', 'max:365']`
    - `presence_max_hours`: `['sometimes', 'integer', 'min:1', 'max:72']`
    - `ledger_enabled`: `['sometimes', 'boolean']`
    - `default_revenue_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `max_proxies_per_holder`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `reimbursement_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `shift_alert_days`: `['sometimes', 'integer', 'min:0', 'max:60']`
    - `volunteer_expiry_alert_days`: `['sometimes', 'integer', 'min:1', 'max:365']`
    - `donation_receipt_prefix`: `['sometimes', 'string', 'max:20']`
    - `donation_revenue_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `five_per_mille_revenue_account_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `lex398_enabled`: `['sometimes', 'boolean']`
    - `lex398_since`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/shift-assignments/{id}/substitute`

- **Route Name**: `api.v1.associations.shift-assignments.substitute`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@substitute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ShiftVolunteerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `volunteer_id`: `['required', 'uuid', TenantRules::exists('assoc_volunteers')]`
    - `is_available`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'shift'`
- **Service / Action Calls**: `$this->shifts->substitute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/shift-assignments/{id}/substitution-request`

- **Route Name**: `api.v1.associations.shift-assignments.substitution-request`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@requestSubstitution`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->shifts->requestSubstitution()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/shifts/attention`

- **Route Name**: `api.v1.associations.shifts.attention`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@attention`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `days` (default: `7`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->shifts->needingAttention()`, `$this->shifts->coverage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/shifts/{id}/assignments`

- **Route Name**: `api.v1.associations.shifts.assignments.store`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ShiftVolunteerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `volunteer_id`: `['required', 'uuid', TenantRules::exists('assoc_volunteers')]`
    - `is_available`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->shifts->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/shifts/{id}/availability`

- **Route Name**: `api.v1.associations.shifts.availability`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `is_available` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ShiftVolunteerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `volunteer_id`: `['required', 'uuid', TenantRules::exists('assoc_volunteers')]`
    - `is_available`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->shifts->setAvailability()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/shifts/{id}/coverage`

- **Route Name**: `api.v1.associations.shifts.coverage`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@coverage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->shifts->coverage(Shift::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->shifts->coverage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/sponsor-contracts/{id}/document`

- **Route Name**: `api.v1.associations.sponsor-contracts.document.store`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@attachContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreFileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('associations.upload_max_kilobytes'), 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,xlsx,ods,txt']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sponsor-contracts/{id}/document`

- **Route Name**: `api.v1.associations.sponsor-contracts.document`
- **Action**: `Modules\Associations\Http\Controllers\FundraisingController@downloadContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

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

### `POST /api/v1/associations/sport-contracts/{id}/document`

- **Route Name**: `api.v1.associations.sport-contracts.document.store`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@attach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\StoreFileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('associations.upload_max_kilobytes'), 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,xlsx,ods,txt']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sport-contracts/{id}/document`

- **Route Name**: `api.v1.associations.sport-contracts.document`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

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

### `GET|HEAD /api/v1/associations/sport/compensations`

- **Route Name**: `api.v1.associations.sport.compensations.index`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@compensations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `year`
  - `collaborator_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/sport/compensations`

- **Route Name**: `api.v1.associations.sport.compensations.store`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@record`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\RecordSportCompensationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `collaborator_id`: `['required', 'uuid', TenantRules::exists('assoc_sport_collaborators')]`
    - `contract_id`: `['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_sport_contracts')]`
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `paid_on`: `['required', 'date']`
    - `gross_amount`: `['required', 'regex:/^\d{1,12}(\.\d{1,2})?$/', 'not_in:0,0.0,0.00']`
    - `contribution_base`: `$amount`
    - `contribution_amount`: `$amount`
    - `withholding_base`: `$amount`
    - `withholding_amount`: `$amount`
    - `hours`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:10000']`
    - `payment_method`: `['sometimes', 'nullable', Rule::in(['cash', 'bank'])]`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sport->recordCompensation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sport/expiries`

- **Route Name**: `api.v1.associations.sport.expiries`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@expiries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `days` (default: `30`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sport->insuranceExpiries()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sport/{year}/accountant-csv`

- **Route Name**: `api.v1.associations.sport.accountant-csv`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@accountantCsv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sport->accountantCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sport/{year}/registry-csv`

- **Route Name**: `api.v1.associations.sport.registry-csv`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@registryCsv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sport->registryCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sport/{year}/single-book`

- **Route Name**: `api.v1.associations.sport.single-book`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@singleBook`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->sport->singleBook((int) $year)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sport->singleBook()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sport/{year}/single-book/csv`

- **Route Name**: `api.v1.associations.sport.single-book.csv`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@singleBookCsv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sport->singleBookCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/sport/{year}/thresholds`

- **Route Name**: `api.v1.associations.sport.thresholds`
- **Action**: `Modules\Associations\Http\Controllers\SportWorkController@thresholds`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->sport->thresholds((int) $year)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sport->thresholds()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statement-filings/{id}/csv`

- **Route Name**: `api.v1.associations.statement-filings.csv`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@csv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->filings->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/statement-filings/{id}/filed`

- **Route Name**: `api.v1.associations.statement-filings.filed`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@markFiled`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->filings->markFiled()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statement-filings/{id}/pdf`

- **Route Name**: `api.v1.associations.statement-filings.pdf`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@printable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->filings->printable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/filings`

- **Route Name**: `api.v1.associations.statements.filings.index`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@filingsIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/mappings`

- **Route Name**: `api.v1.associations.statements.mappings.index`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@mappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `scheme`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/statements/mappings`

- **Route Name**: `api.v1.associations.statements.mappings.store`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@storeMapping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveStatementMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scheme`: `['required', Rule::in(['A', 'B', 'D'])]`
    - `line_code`: `['required', 'string', static function (string $attribute, mixed $value, Closure $fail) use ($scheme): void {
    if (!is_string($value) || !ThirdSectorScheme::isLine($scheme, $value)) {
        $fail(__('association_finance.line_unknown'));
    }
}]`
    - `account_id`: `['required', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', 'prohibited_if:scheme,A', TenantRules::exists('cost_centers')]`
    - `is_commercial`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($exists)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/statements/mappings/{id}`

- **Route Name**: `api.v1.associations.statements.mappings.update`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@updateMapping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\SaveStatementMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scheme`: `['required', Rule::in(['A', 'B', 'D'])]`
    - `line_code`: `['required', 'string', static function (string $attribute, mixed $value, Closure $fail) use ($scheme): void {
    if (!is_string($value) || !ThirdSectorScheme::isLine($scheme, $value)) {
        $fail(__('association_finance.line_unknown'));
    }
}]`
    - `account_id`: `['required', 'uuid', TenantRules::exists('chart_of_accounts')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', 'prohibited_if:scheme,A', TenantRules::exists('cost_centers')]`
    - `is_commercial`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/associations/statements/mappings/{id}`

- **Route Name**: `api.v1.associations.statements.mappings.destroy`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@destroyMapping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/schemes`

- **Route Name**: `api.v1.associations.statements.schemes`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@schemes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['source' => ThirdSectorScheme::Source, 'A' => ThirdSectorScheme::BalanceSheet, 'B' => ThirdSectorScheme::ManagementReport, 'D' => ThirdSectorScheme::CashReport, 'C' => ThirdSectorScheme::MissionReportPoints]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/{year}/balance-sheet`

- **Route Name**: `api.v1.associations.statements.balance-sheet`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@balanceSheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->statements->balanceSheet((int) $year), 'meta' => ['source' => ThirdSectorScheme::Source]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->balanceSheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/{year}/cash-report`

- **Route Name**: `api.v1.associations.statements.cash-report`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@cashReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->statements->cashReport((int) $year, $this->costCenters($request)), 'meta' => ['source' => ThirdSectorScheme::Source]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->cashReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/{year}/checks`

- **Route Name**: `api.v1.associations.statements.checks`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@checks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`
- **Query/Input Estratti**:
  - `form`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->filings->checks((int) $year, $form)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->filings->checks()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/statements/{year}/filings`

- **Route Name**: `api.v1.associations.statements.filings.store`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@prepare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\PrepareFilingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `form`: `['required', Rule::in(ThirdSectorFilingService::Forms)]`
    - `reference`: `['sometimes', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->filings->prepare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/{year}/management-report`

- **Route Name**: `api.v1.associations.statements.management-report`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@managementReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->statements->managementReport((int) $year, $this->costCenters($request)), 'meta' => ['source' => ThirdSectorScheme::Source]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->managementReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/statements/{year}/mission-report`

- **Route Name**: `api.v1.associations.statements.mission-report`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@missionReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->filings->missionOutline((int) $year), 'meta' => ['texts_written_by_the_body' => true]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->filings->missionOutline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/associations/statements/{year}/mission-report`

- **Route Name**: `api.v1.associations.statements.mission-report.save`
- **Action**: `Modules\Associations\Http\Controllers\StatementController@saveMissionReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MissionReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `answers`: `['required', 'array', 'max:24']`
    - `answers.*`: `['nullable', 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->filings->saveMissionAnswers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/associations/ticket-types/{id}/registrations`

- **Route Name**: `api.v1.associations.ticket-types.registrations.store`
- **Action**: `Modules\Associations\Http\Controllers\EventController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Associations\Http\Requests\MemberReferenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_id`: `['required', 'uuid', TenantRules::exists('assoc_members')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticketType`
- **Service / Action Calls**: `$this->events->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/volunteers/expiries`

- **Route Name**: `api.v1.associations.volunteers.expiries`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@expiries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `days` (default: `30`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/associations/volunteers/year/{year}`

- **Route Name**: `api.v1.associations.volunteers.year`
- **Action**: `Modules\Associations\Http\Controllers\VolunteerController@ofYear`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:associations`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Associations\Http\Resources\AssociationRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['member.contact:id,first_name,last_name', 'trainings']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

